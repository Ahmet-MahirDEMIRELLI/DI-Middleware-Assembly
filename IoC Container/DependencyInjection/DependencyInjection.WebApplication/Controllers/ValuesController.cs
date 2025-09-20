using DependencyInjection.Application;
using Microsoft.AspNetCore.Mvc;

namespace DependencyInjection.WebApplication.Controllers;
[Route("api/[controller]")]
[ApiController]
/* public class ValuesController : ControllerBase
{
    private readonly Builder _builder;
    public ValuesController(Builder builder)
    {
        _builder = builder;
    }

    [HttpGet]
    public IActionResult Get()
    {
        _builder.BuildHouse();
        return Ok();
    }
}*/

/*public class ValuesController(Builder builder, Product product) : ControllerBase // sadece private, readonly gelmez
{

    [HttpGet]
    public IActionResult Get()
    {
        builder.BuildHouse();
        builder.PrintNailNum();
        product.PrintNailNum();
        product.IncNailNum();
        return Ok();
    }
}*/

/*public class ValuesController(IBuilder builder, Product product) : ControllerBase // sadece private, readonly gelmez
{

    [HttpGet]
    public IActionResult Get()
    {
        builder.BuildHouse();
        return Ok();
    }
}*/

public class ValuesController(ProductCreateCommand productCommand) : ControllerBase
{

    [HttpGet]
    public IActionResult Get()
    {
        productCommand.Handle("Domates");
        return Ok();
    }
}
