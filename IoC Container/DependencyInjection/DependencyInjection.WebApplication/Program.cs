using DependencyInjection.Application;
using DependencyInjection.Infrastructure;
using DependencyInjection.WebApplication;

var builder = WebApplication.CreateBuilder(args);

// 1. Parça (Service Collection)
// Ýhtiyaç duyulduðunda hangi classýn nereden ve nasýl instance türetileceðini
// bilgi olarak saklayan bir registration yapýsý / container

builder.Services.AddHttpContextAccessor();

builder.Services.AddControllers();

// builder.Services returns IServiceCollection

builder.Services.AddSingleton<Product>();
builder.Services.AddSingleton<Hammer>();
// builder.Services.AddTransient<Nail>();  // Transiet --> Her istek için ayrý instance üretir
// builder.Services.AddScoped<Nail>(); // Scoped --> Ýstek sayýsýndan baðýmsýz olarak tek instance üretir
builder.Services.AddSingleton<Nail>(); // Singleton --> Ýstek sayýsýndan baðýmsýz olarak tek instance üretir, uygulama kapanana kadar kill edilmez
builder.Services.AddSingleton<Builder>();
builder.Services.AddSingleton<BuilderNew>();

//builder.Services.AddScoped<IBuilder, Builder>();
builder.Services.AddScoped<IBuilder, BuilderNew>();


// Çok katlý mimaride Dependency Injection
builder.Services.AddScoped<ProductCreateCommand>();
//builder.Services.AddScoped<IProductService, ProductService>(); // service registration
builder.Services.AddInfrastructure();

builder.Services.AddHostedService<LogBackgroundService>();

var app = builder.Build();

// 2. Parça (Service Provider)
// Bu container'ýn execute esnasýnda o class istenilirse instance türeten mekanizmasý

// app.Services returns IServiceProvider

app.MapGet("/test_1", () =>
{
    var hammer = app.Services.GetRequiredService<Hammer>();
    var nail = app.Services.GetRequiredService<Nail>();
    var b = new Builder(hammer, nail);
    b.BuildHouse();
    return Results.Ok();
});

app.MapGet("/test_2", () =>
{
    var b = app.Services.GetRequiredService<Builder>();
    b.BuildHouse();
    return Results.Ok();
});

app.MapGet("/test_3", (Builder b) =>
{
    b.BuildHouse();
    return Results.Ok();
});

app.MapControllers();

app.Run();


public class Hammer
{
    public void Use()
    {
        Console.WriteLine("Çekiþ kullanýldý");
    }
}

public class Nail
{
    public int Num { get; set; } = 0;
    public void Use()
    {
        Console.WriteLine("Çivi kullanýldý");
    }
}

public interface IBuilder
{
    void BuildHouse();
}

public class Builder : IBuilder
{
    Hammer _hammer;
    Nail _nail;

    public Builder(Hammer hammer, Nail nail)
    {
        _hammer = hammer;
        _nail = nail;
        _nail.Num = 5;
    }

    public void BuildHouse()
    {
        _hammer.Use();
        _nail.Use();
        Console.WriteLine("Ev inþa edildi");
    }

    public void PrintNailNum()
    {
        Console.WriteLine("Builder --> Nail num: {0}", _nail.Num);
    }
}

public class BuilderNew(Hammer hammer, Nail nail) : IBuilder
{
    public void BuildHouse()
    {
        nail.Use();
        hammer.Use();
        Console.WriteLine("Ev inþa edildi");
    }
}

public class Product
{
    Nail _nail;
    public Product(Nail nail)
    {
        _nail = nail;
        _nail.Num += 7;
    }

    public void PrintNailNum()
    {
        Console.WriteLine("Product --> Nail num: {0}", _nail.Num);
    }

    public void IncNailNum()
    {
        _nail.Num++;
    }
}