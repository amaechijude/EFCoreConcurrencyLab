using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EFCoreConcurrencyLabs;

[ApiController]
[Route("demo")]
public class DemoController(
    ParallelDemoService demoService,
    ParallelFixedService fixedService,
    ProductSummaryService summaryService,
    AppDbContext context)
    : ControllerBase
{
    private readonly ParallelDemoService _demoService = demoService;
    private readonly ParallelFixedService _fixedService = fixedService;
    private readonly ProductSummaryService _summaryService = summaryService;
    private readonly AppDbContext _context = context;

    [HttpGet("fail/whenall")]
    public async Task<IActionResult> FailWhenAll(CancellationToken ct)
    {
        try
        {
            await _demoService.RunParallelTaskWhenAll(ct);
            return Ok("Success");
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Name = nameof(FailWhenAll), ex.Message });
        }
    }

    [HttpGet("fail/parallelforeach")]
    public async Task<IActionResult> FailParallel(CancellationToken ct)
    {
        try
        {
            await _demoService.RunParallelForEachAsync(ct);
            return Ok("Success");
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Name = nameof(FailParallel), ex.Message });
        }
    }

    [HttpGet("fix/whenall")]
    public async Task<IActionResult> FixWhenAll(CancellationToken ct)
    {
        await _fixedService.RunParallelTaskWhenAll(ct);
        return Ok(new { Name = nameof(FixWhenAll), Message = "Success" });
    }

    [HttpGet("fix/parallelforeach")]
    public async Task<IActionResult> FixParallel(CancellationToken ct)
    {
        await _fixedService.RunParallelForEachAsync(ct);
        return Ok(new { Name = nameof(FixParallel), Message = "Success" });
    }
    [HttpPost("seed")]
    public async Task<IActionResult> SeedProducts()
    {
        if (await _context.Products.CountAsync() < 10)
        {
            var products = Enumerable.Range(1, 10).Select(i => new Product { Name = $"Product {i}" });
            _context.Products.AddRange(products);
            await _context.SaveChangesAsync();
        }
        return Ok($"Product count: {await _context.Products.CountAsync()}");
    }

    [HttpGet("summary/direct")]
    public async Task<IActionResult> SummaryDirect()
    {
        var ids = await _context.Products.Select(p => p.Id).Take(5).ToListAsync();
        try
        {
            var results = await _summaryService.GetSummariesDirectAsync(ids);
            return Ok(results);
        }
        catch (Exception ex)
        {
             return StatusCode(500, new { Name = nameof(SummaryDirect), ex.Message });
        }
    }

    [HttpGet("summary/factory")]
    public async Task<IActionResult> SummaryFactory()
    {
        var ids = await _context.Products.Select(p => p.Id).Take(5).ToListAsync();
        var results = await _summaryService.GetSummariesFactoryAsync(ids);
        return Ok(results);
    }
}
