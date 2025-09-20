
namespace Middleware.WebAPI;

public class ExampleMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        // context üzerinden gereken işlemler
        await next(context);
    }
}
