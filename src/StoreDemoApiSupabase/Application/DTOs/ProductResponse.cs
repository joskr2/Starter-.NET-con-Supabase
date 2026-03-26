namespace StoreDemoApiSupabase.Application.DTOs;

public record ProductResponse(
    int Id,
    string Name,
    decimal Price,
    string? Description,
    DateTime CreatedAt
);
