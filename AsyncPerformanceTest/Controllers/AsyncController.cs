using AsyncPerformanceTest.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AsyncPerformanceTest.Controllers;

public class AsyncController : BaseController
{
    public AsyncController(AppDbContext dbContext)
    {
        DbContext = dbContext;
    }

    public AppDbContext DbContext { get; }

    [HttpGet("products")]
    public async Task<IActionResult> GetProducts()
    {
        var products = await DbContext.Products.ToListAsync();
        return Ok(products);
    }
}
