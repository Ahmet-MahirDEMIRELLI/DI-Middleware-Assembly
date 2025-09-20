using Microsoft.AspNetCore.RateLimiting;
using Middleware.WebAPI;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddCors();
builder.Services.AddOpenApi();
builder.Services.AddRateLimiter(conf =>
{
    conf.AddFixedWindowLimiter("fixed", (opt) =>
    {
        opt.Window = TimeSpan.FromSeconds(5);
    });
});

builder.Services.AddTransient<ExampleMiddleware>();

builder.Services.AddExceptionHandler<ExceptionHandler>().AddProblemDetails();

var app = builder.Build();

app.MapOpenApi(); // Endpoint'lerin json formatýnda listelenmesini saðlar

app.MapScalarApiReference();

app.UseHttpsRedirection(); // http isteklerini https'e çevirir

app.UseCors(x => x.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());

app.UseStaticFiles(); // amd_circle.png'ye dýþardan ulaþýlabilmesi için --> url/amd_circle.png olarak

app.UseRateLimiter();

app.UseAuthentication(); // giriþ kontrolü
app.UseAuthorization(); // yetki kontrolü

// custom middleware
app.UseExceptionHandler();
app.UseMiddleware<ExampleMiddleware>();
/*app.Use((context, next) =>
{
    return next(context);
});*/

app.Use(async (context, next) =>
{
    await next(context);
});

app.MapControllers();

app.Run();
