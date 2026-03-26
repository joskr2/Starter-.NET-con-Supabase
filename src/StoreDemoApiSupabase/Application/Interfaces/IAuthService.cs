using StoreDemoApiSupabase.Application.DTOs.Auth;

namespace StoreDemoApiSupabase.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task LogoutAsync(CancellationToken ct = default);
    Task<UserResponse?> GetCurrentUserAsync(CancellationToken ct = default);
}