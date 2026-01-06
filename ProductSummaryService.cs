using Microsoft.EntityFrameworkCore;

namespace EFCoreConcurrencyLabs;

public class ProductSummaryService(AppDbContext context, IDbContextFactory<AppDbContext> contextFactory)
{
    private readonly AppDbContext _context = context;
    private readonly IDbContextFactory<AppDbContext> _contextFactory = contextFactory;

    // Helper method that simulates the "Service" logic
    private async Task<string> GetProductSummaryInternalAsync(AppDbContext ctx, int id)
    {
        // Simulate some work
        var product = await ctx.Products.FindAsync(id);
        return product != null ? $"{product.Name} (ID: {product.Id})" : "Not Found";
    }

    // SCENARIO 1: FAILS due to concurrency on the same _context
    public async Task<List<string>> GetSummariesDirectAsync(List<int> ids)
    {
        var tasks = ids.Select(id => GetProductSummaryInternalAsync(_context, id));
        var results = await Task.WhenAll(tasks);
        return results.ToList();
    }

    // SCENARIO 2: SUCCEEDS by creating a fresh context per operation
    public async Task<List<string>> GetSummariesFactoryAsync(List<int> ids)
    {
        var tasks = ids.Select(async id =>
        {
            using var ctx = await _contextFactory.CreateDbContextAsync();
            return await GetProductSummaryInternalAsync(ctx, id);
        });

        var results = await Task.WhenAll(tasks);
        return results.ToList();
    }
}
