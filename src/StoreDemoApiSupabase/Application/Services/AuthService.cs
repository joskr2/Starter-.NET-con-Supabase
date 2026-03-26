using StoreDemoApiSupabase.Application.DTOs.Auth;
using StoreDemoApiSupabase.Application.Interfaces;
using Supabase;

namespace StoreDemoApiSupabase.Application.Services;

public class AuthService(Client client, ILogger<AuthService> logger) : IAuthService
{
    private readonly ILogger<AuthService> _logger = logger;

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Registering user {Email}", request.Email);

        var session = await client.Auth.SignUp(request.Email, request.Password);

        return new AuthResponse(
            session.AccessToken,
            session.RefreshToken,
            session.TokenType,
            (int)session.ExpiresIn,
            new UserDto(session.User!.Id, session.User.Email!)
        );
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Logging in user {Email}", request.Email);

        var session = await client.Auth.SignIn(request.Email, request.Password);

        return new AuthResponse(
            session.AccessToken,
            session.RefreshToken,
            session.TokenType,
            (int)session.ExpiresIn,
            new UserDto(session.User!.Id, session.User.Email!)
        );
    }

    public async Task LogoutAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("Logging out user");
        await client.Auth.SignOut();
    }

    public async Task<UserResponse?> GetCurrentUserAsync(CancellationToken ct = default)
    {
        var session = client.Auth.CurrentSession;
        if (session?.User == null) return null;

        return new UserResponse(
            session.User.Id,
            session.User.Email!,
            session.User.CreatedAt
        );
    }
}