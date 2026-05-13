using Microsoft.AspNetCore.Mvc;

namespace BillingPlatform.API.Controllers;

[ApiController]
[Route("/")]
public class HomeController : ControllerBase
{    public IActionResult Get()
    {
        return Ok("Hi, Welcome to my webpage");
    }
}
