using StoreDemoApiSupabase.Application.DTOs.Auth;
using StoreDemoApiSupabase.Application.Interfaces;
using StoreDemoApiSupabase.Infrastructure.Data;
using Supabase;

namespace StoreDemoApiSupabase.Application.Services;

public class AuthService(ISupabaseClientFactory clientFactory, ILogger<AuthService> logger) : IAuthService
{
    private Supabase.Client Client => clientFactory.GetClient();

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Registering user {Email}", request.Email);

        var session = await Client.Auth.SignUp(request.Email, request.Password) ?? throw new InvalidOperationException("Session missing from Supabase response");
        if (session.User == null)
            throw new InvalidOperationException("User data missing from Supabase session");

        ArgumentNullException.ThrowIfNull(session.AccessToken);
        ArgumentNullException.ThrowIfNull(session.RefreshToken);
        ArgumentNullException.ThrowIfNull(session.TokenType);
        ArgumentNullException.ThrowIfNull(session.User.Id);
        ArgumentNullException.ThrowIfNull(session.User.Email);

        return new AuthResponse(
            session.AccessToken,
            session.RefreshToken,
            session.TokenType,
            (int)session.ExpiresIn,
            new UserDto(session.User.Id, session.User.Email)
        );
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Logging in user {Email}", request.Email);

        try
        {
            var session = await Client.Auth.SignIn(request.Email, request.Password) ?? throw new InvalidOperationException("Session missing from Supabase response");
            if (session.User == null)
                throw new InvalidOperationException("User data missing from Supabase session");

            ArgumentNullException.ThrowIfNull(session.AccessToken);
            ArgumentNullException.ThrowIfNull(session.RefreshToken);
            ArgumentNullException.ThrowIfNull(session.TokenType);
            ArgumentNullException.ThrowIfNull(session.User.Id);
            ArgumentNullException.ThrowIfNull(session.User.Email);

            return new AuthResponse(
                session.AccessToken,
                session.RefreshToken,
                session.TokenType,
                (int)session.ExpiresIn,
                new UserDto(session.User.Id, session.User.Email)
            );
        }
        catch (Exception ex)
        {
            logger.LogWarning("Login failed for {Email}: {Message}", request.Email, ex.Message);
            throw new ArgumentException("Invalid credentials");
        }
    }

    public async Task LogoutAsync(CancellationToken ct = default)
    {
        logger.LogInformation("Logging out user");
        await Client.Auth.SignOut();
    }

    public async Task<UserResponse?> GetCurrentUserAsync(CancellationToken ct = default)
    {
        var session = Client.Auth.CurrentSession;
        if (session?.User == null) return null;

        ArgumentNullException.ThrowIfNull(session.User.Id);
        ArgumentNullException.ThrowIfNull(session.User.Email);

        return new UserResponse(
            session.User.Id,
            session.User.Email,
            session.User.CreatedAt
        );
    }
}
