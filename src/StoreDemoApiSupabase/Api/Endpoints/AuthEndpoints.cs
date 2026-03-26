using StoreDemoApiSupabase.Application.DTOs.Auth;
using StoreDemoApiSupabase.Application.Interfaces;

namespace StoreDemoApiSupabase.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/auth")
            .WithTags("Authentication");

        group.MapPost("/register", async (RegisterRequest request, IAuthService authService, CancellationToken ct) =>
        {
            var response = await authService.RegisterAsync(request, ct);
            return Results.Created($"/auth/me", response);
        })
        .WithName("Register")
        .AddFluentValidationFilter<RegisterRequest>();

        group.MapPost("/login", async (LoginRequest request, IAuthService authService, CancellationToken ct) =>
        {
            var response = await authService.LoginAsync(request, ct);
            return Results.Ok(response);
        })
        .WithName("Login")
        .AddFluentValidationFilter<LoginRequest>();

        group.MapPost("/logout", async (IAuthService authService, CancellationToken ct) =>
        {
            await authService.LogoutAsync(ct);
            return Results.NoContent();
        })
        .WithName("Logout");

        group.MapGet("/me", async (IAuthService authService, CancellationToken ct) =>
        {
            var user = await authService.GetCurrentUserAsync(ct);
            return user is null ? Results.Unauthorized() : Results.Ok(user);
        })
        .WithName("GetCurrentUser");
    }
}