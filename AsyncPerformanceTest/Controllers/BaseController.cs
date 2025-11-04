using AsyncPerformanceTest.Data;
using Microsoft.AspNetCore.Mvc;

namespace AsyncPerformanceTest.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BaseController : ControllerBase
{
    public BaseController()
    {
    }
}
