namespace StoreDemoApiSupabase.Application.DTOs;

public record UpdateProductRequest(
    string Name,
    decimal Price,
    string? Description
);
