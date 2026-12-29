using FChat.Application.Abstractions.Outbox;
using FChat.Domain.Entities;
using FChat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using FChat.Infrastructure.Configuration.Options;

namespace FChat.Infrastructure.Outbox;

public sealed class OutboxProcessor : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxProcessor> _logger;
    private readonly int _batchSize;
    private readonly int _maxAttempts;
    private readonly TimeSpan _pollInterval;

    public OutboxProcessor(
        IServiceScopeFactory scopeFactory,
        IOptions<OutboxOptions> options,
        ILogger<OutboxProcessor> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        var settings = options.Value;
        _batchSize = settings.BatchSize > 0 ? settings.BatchSize : 20;
        _maxAttempts = settings.MaxAttempts > 0 ? settings.MaxAttempts : 10;
        _pollInterval = TimeSpan.FromSeconds(settings.PollIntervalSeconds > 0 ? settings.PollIntervalSeconds : 5);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_pollInterval);

        do
        {
            try
            {
                await ProcessBatchAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "The outbox processing cycle failed.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task ProcessBatchAsync(CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var now = DateTimeOffset.UtcNow;
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        var messages = await context.OutboxMessages
            .FromSqlInterpolated($"""
                SELECT *
                FROM outbox_messages
                WHERE processed_on_utc IS NULL
                  AND attempt_count < {_maxAttempts}
                  AND (available_on_utc IS NULL OR available_on_utc <= {now})
                ORDER BY occurred_on_utc
                LIMIT {_batchSize}
                FOR UPDATE SKIP LOCKED
                """)
            .ToListAsync(cancellationToken);

        if (messages.Count == 0)
        {
            await transaction.CommitAsync(cancellationToken);
            return;
        }

        foreach (var message in messages)
        {
            await ProcessMessageAsync(message, scope.ServiceProvider, context, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    private async Task ProcessMessageAsync(
        OutboxMessage message,
        IServiceProvider serviceProvider,
        ApplicationDbContext context,
        CancellationToken cancellationToken)
    {
        try
        {
            var consumer = serviceProvider.GetKeyedService<IOutboxConsumer>(message.EventType);
            if (consumer is null)
            {
                throw new InvalidOperationException(
                    $"No consumer is registered for outbox event '{message.EventType}'.");
            }

            await consumer.ConsumeAsync(message, cancellationToken);
            message.ProcessedOnUtc = DateTimeOffset.UtcNow;
            message.AvailableOnUtc = null;
            message.LastError = null;

            await context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Processed outbox message {MessageId} of type {EventType}.", message.Id, message.EventType);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            message.AttemptCount++;
            message.LastError = exception.Message[..Math.Min(exception.Message.Length, 4000)];
            message.AvailableOnUtc = message.AttemptCount >= _maxAttempts
                ? null
                : DateTimeOffset.UtcNow.Add(BackoffFor(message.AttemptCount));

            await context.SaveChangesAsync(cancellationToken);
            _logger.LogError(exception,
                "Failed to process outbox message {MessageId} of type {EventType}. Attempt {Attempt}/{MaxAttempts}.",
                message.Id, message.EventType, message.AttemptCount, _maxAttempts);
        }
    }

    private static TimeSpan BackoffFor(int attempt)
    {
        var seconds = Math.Min(Math.Pow(2, attempt), 300); // 2^x til 300
        return TimeSpan.FromSeconds(seconds);
    }

}
