using Microsoft.AspNetCore.Mvc;

namespace Middleware.WebAPI.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ValuesController : ControllerBase
{
    [HttpGet]
    public IActionResult Method(string name)
    {
        if (name.Equals("taken")) throw new ArgumentException("name");
        return Ok();
    }
}
