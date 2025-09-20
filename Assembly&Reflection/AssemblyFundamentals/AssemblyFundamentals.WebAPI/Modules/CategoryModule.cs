using AssemblyFundamentals.MyEndpoints;

namespace AssemblyFundamentals.WebAPI.Modules;

public class CategoryModule : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder builder)
    {
        var app = builder.MapGroup("categories").WithTags("Categories");
        app.MapGet(string.Empty, () => { });
        app.MapPost(string.Empty, () => { });
        app.MapPut(string.Empty, () => { });
        app.MapDelete(string.Empty, () => { });
    }
}
