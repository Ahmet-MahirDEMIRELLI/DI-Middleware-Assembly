using DependencyInjection.Application;
using DependencyInjection.Domain;
using DependencyInjection.Infrastructure.Context;


namespace DependencyInjection.Infrastructure.Service;
public class ProductService(ApplicationDbContext context) : IProductService
{
    public void Create(string name)
    {
        Product prodcut = new()
        {
            Name = name
        };
        context.Products.Add(prodcut);
        context.SaveChanges();
    }
}
