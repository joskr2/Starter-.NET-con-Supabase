using FluentValidation;
using StoreDemoApiSupabase.Application.DTOs.Auth;
using StoreDemoApiSupabase.Application.Interfaces;
using StoreDemoApiSupabase.Application.Services;
using StoreDemoApiSupabase.Application.Validators;
using StoreDemoApiSupabase.Configuration;
using StoreDemoApiSupabase.Infrastructure.Data;
using StoreDemoApiSupabase.Infrastructure.Data.Repositories;

namespace StoreDemoApiSupabase.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SupabaseOptions>(
            configuration.GetSection(SupabaseOptions.SectionName));

        var supabaseOptions = configuration.GetSection(SupabaseOptions.SectionName).Get<SupabaseOptions>();

        if (string.IsNullOrEmpty(supabaseOptions?.Url))
            throw new InvalidOperationException("Supabase:Url configuration is required");
        if (string.IsNullOrEmpty(supabaseOptions?.Key))
            throw new InvalidOperationException("Supabase:Key configuration is required");

        var client = new Supabase.Client(supabaseOptions.Url, supabaseOptions.Key);
        services.AddSingleton<ISupabaseClientFactory>(new SupabaseClientFactory(client));
        services.AddHostedService<SupabaseInitializeService>();

        services.AddScoped<IProductRepository, SupabaseProductRepository>();
        services.AddScoped<IProductService, ProductService>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();
        services.AddScoped<IValidator<RegisterRequest>, RegisterRequestValidator>();

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        return services;
    }
}
