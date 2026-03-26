namespace StoreDemoApiSupabase.Application.DTOs.Auth;

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    string TokenType,
    int ExpiresIn,
    UserDto User
);

public record UserDto(
    string Id,
    string Email
);