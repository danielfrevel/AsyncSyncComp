using AsyncPerformanceTest.Data;
using Microsoft.AspNetCore.Mvc;

namespace AsyncPerformanceTest.Controllers;

public class SyncController : BaseController
{
    public SyncController(AppDbContext dbContext)
    {
        DbContext = dbContext;
    }

    public AppDbContext DbContext { get; }

    [HttpGet("products")]
    public IActionResult GetProducts()
    {
        try
        {
            var products = DbContext.Products.ToList();
            return Ok(products);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
