using FChat.Infrastructure;
using FChat.API.Extensions;
using FChat.Application;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddInfrastructure(builder.Configuration); // Add Infrastructure services
builder.Services.AddApplication();                         // Add Application services
builder.Services.AddApiServices(builder.Configuration);

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication(); // Add authentication middleware
app.UseAuthorization(); // Add authorization middleware

app.MapControllers();

await app.ApplyMigrationsAsync(); // Apply migrations on startup
await app.SeedRolesAsync(); // Seed roles on startup

app.Run();
