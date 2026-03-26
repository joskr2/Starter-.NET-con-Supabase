using Serilog;
using Scalar.AspNetCore;
using StoreDemoApiSupabase.Api.Endpoints;
using StoreDemoApiSupabase.Api.Extensions;
using StoreDemoApiSupabase.Api.Middleware;
using StoreDemoApiSupabase.Application.Services;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/app-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddApplicationServices(builder.Configuration);

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapProductEndpoints();

app.MapAuthEndpoints();

app.Run();
