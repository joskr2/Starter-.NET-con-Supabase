using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace StoreDemoApiSupabase.Api.Endpoints;

public class FluentValidationFilter<TRequest> : IEndpointFilter where TRequest : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
    if (context.HttpContext.RequestServices.GetService(typeof(IValidator<TRequest>)) is not IValidator<TRequest> validator) return await next(context);

    var request = context.Arguments.OfType<TRequest>().FirstOrDefault();
        if (request == null) return await next(context);

        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
            return Results.BadRequest(result.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        return await next(context);
    }
}

public static class FluentValidationFilterExtensions
{
    public static RouteHandlerBuilder AddFluentValidationFilter<TRequest>(this RouteHandlerBuilder builder) where TRequest : class
    {
        builder.AddEndpointFilter<FluentValidationFilter<TRequest>>();
        return builder;
    }
}
