using EggPalAPI.Models;
using Microsoft.EntityFrameworkCore;
using EggPalAPI.Repository;
using EggPalAPI.Services;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// this allows the api to be accessed from the frontend
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});

// this connect the application to the database
builder.Services.AddDbContext<EggpalContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnectionString")));

builder.Services.AddScoped<LogRepository>();
builder.Services.AddScoped<DashboardRepository>();
builder.Services.AddScoped<AnalyticsRepository>();
builder.Services.AddScoped<LogService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<AnalyticsService>();

builder.Services.AddControllers().AddJsonOptions(options =>
{
    // Ensure response matches frontend model shape (camelCase: month/days/date/totals/small...)
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
