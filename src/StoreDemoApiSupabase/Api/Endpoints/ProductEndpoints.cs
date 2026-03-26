using StoreDemoApiSupabase.Application.DTOs;
using StoreDemoApiSupabase.Application.Interfaces;

namespace StoreDemoApiSupabase.Api.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/products")
            .WithTags("Products");

        group.MapGet("/", async (int page = 1, int pageSize = 20, IProductService service = null!, CancellationToken ct = default) =>
        {
            var products = await service.GetAllAsync(page, pageSize, ct);
            return Results.Ok(products);
        })
        .WithName("GetProducts");

        group.MapGet("/{id:int}", async (int id, IProductService service, CancellationToken ct) =>
        {
            var product = await service.GetByIdAsync(id, ct);
            return product is null ? Results.NotFound() : Results.Ok(product);
        })
        .WithName("GetProductById");

        group.MapPost("/", async (CreateProductRequest request, IProductService service, CancellationToken ct) =>
        {
            var product = await service.CreateAsync(request, ct);
            return Results.Created($"/products/{product.Id}", product);
        })
        .WithName("CreateProduct")
        .RequireAuth()
        .AddFluentValidationFilter<CreateProductRequest>();

        group.MapPut("/{id:int}", async (int id, UpdateProductRequest request, IProductService service, CancellationToken ct) =>
        {
            var product = await service.UpdateAsync(id, request, ct);
            return product is null ? Results.NotFound() : Results.Ok(product);
        })
        .WithName("UpdateProduct")
        .RequireAuth()
        .AddFluentValidationFilter<UpdateProductRequest>();

        group.MapDelete("/{id:int}", async (int id, IProductService service, CancellationToken ct) =>
        {
            var deleted = await service.DeleteAsync(id, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .WithName("DeleteProduct")
        .RequireAuth();
    }
}
