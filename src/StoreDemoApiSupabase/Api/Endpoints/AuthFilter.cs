using StoreDemoApiSupabase.Application.Interfaces;

namespace StoreDemoApiSupabase.Api.Endpoints;

public class RequireAuthFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var authService = context.HttpContext.RequestServices.GetService<IAuthService>();
        
        if (authService == null)
            return Results.Problem("Auth service not available", statusCode: 500);
        
        var user = await authService.GetCurrentUserAsync();
        
        if (user == null)
            return Results.Unauthorized();
        
        return await next(context);
    }
}

public static class AuthFilterExtensions
{
    public static RouteHandlerBuilder RequireAuth(this RouteHandlerBuilder builder)
    {
        builder.AddEndpointFilter<RequireAuthFilter>();
        return builder;
    }
}
