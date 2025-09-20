using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjection.Application;
public class ProductCreateCommand(IProductService productService, IHttpContextAccessor httpAccessor)
{
    public void Handle(string name)
    {
        if (string.IsNullOrEmpty(name)) throw new ArgumentNullException("name");
        productService.Create(name);

        var service = httpAccessor.HttpContext.RequestServices.GetRequiredService<IProductService>();

    }
}
