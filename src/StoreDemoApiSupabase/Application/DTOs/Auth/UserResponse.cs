namespace StoreDemoApiSupabase.Application.DTOs.Auth;

public record UserResponse(
    string Id,
    string Email,
    DateTime CreatedAt
);