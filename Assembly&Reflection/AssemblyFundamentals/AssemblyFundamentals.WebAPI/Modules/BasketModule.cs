using AssemblyFundamentals.MyEndpoints;

namespace AssemblyFundamentals.WebAPI.Modules;

public class BasketModule : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder builder)
    {
        var app = builder.MapGroup("basket").WithTags("Basket");
        app.MapGet(string.Empty, () => { });
        app.MapPost(string.Empty, () => { });
        app.MapPut(string.Empty, () => { });
        app.MapDelete(string.Empty, () => { });
    }
}
