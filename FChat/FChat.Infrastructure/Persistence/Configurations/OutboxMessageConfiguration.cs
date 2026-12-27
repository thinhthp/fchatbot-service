using FChat.Domain.Entities;
using FChat.Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FChat.Infrastructure.Persistence.Configurations;

public sealed class OutboxMessageConfiguration : BaseEntityConfiguration<OutboxMessage>
{
    public override void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        base.Configure(builder);

        builder.ToTable("outbox_messages");
        builder.Property(x => x.EventType)
            .HasColumnName("event_type")
            .HasMaxLength(200)
            .IsRequired();
        builder.Property(x => x.Payload)
            .HasColumnName("payload")
            .HasColumnType("jsonb")
            .IsRequired();
        builder.Property(x => x.OccurredOnUtc)
            .HasColumnName("occurred_on_utc")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
        builder.Property(x => x.ProcessedOnUtc)
            .HasColumnName("processed_on_utc")
            .HasColumnType("timestamp with time zone");
        builder.Property(x => x.AvailableOnUtc)
            .HasColumnName("available_on_utc")
            .HasColumnType("timestamp with time zone");
        builder.Property(x => x.LastError)
            .HasColumnName("last_error")
            .HasColumnType("text");
        builder.Property(x => x.AttemptCount)
            .HasColumnName("attempt_count")
            .HasDefaultValue(0)
            .IsRequired();

        builder.HasIndex(x => new { x.ProcessedOnUtc, x.AvailableOnUtc, x.OccurredOnUtc })
            .HasDatabaseName("ix_outbox_messages_pending");
    }
}
