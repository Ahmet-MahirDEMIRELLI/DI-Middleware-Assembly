using AssemblyFundamentals.MyEndpoints;

namespace AssemblyFundamentals.WebAPI.Modules;

public class ProductModule : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder builder)
    {
        var app = builder.MapGroup("products").WithTags("Products");
        app.MapGet(string.Empty, () => { });
        app.MapPost(string.Empty, () => { });
        app.MapPut(string.Empty, () => { });
        app.MapDelete(string.Empty, () => { });
    }
}
