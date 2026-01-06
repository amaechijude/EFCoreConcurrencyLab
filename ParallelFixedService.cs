using Microsoft.EntityFrameworkCore;

namespace EFCoreConcurrencyLabs;

public class ParallelFixedService(IDbContextFactory<AppDbContext> contextFactory)
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory = contextFactory;

    public async Task RunParallelTaskWhenAll(CancellationToken ct)
    {
        var tasks = new List<Task>();
        for (int i = 0; i < 5; i++)
        {
            tasks.Add(
                Task.Run(
                    async () =>
                    {
                        using var context = await _contextFactory.CreateDbContextAsync();
                        context.Products.Add(new Product { Name = $"Product {Guid.NewGuid()}" });
                        await context.SaveChangesAsync();
                    },
                    ct
                )
            );
        }

        await Task.WhenAll(tasks);
    }

    public async Task RunParallelForEachAsync(CancellationToken ct)
    {
        var items = Enumerable.Range(0, 5);
        await Parallel.ForEachAsync(
            items,
            async (item, token) =>
            {
                using var context = await _contextFactory.CreateDbContextAsync(token);
                context.Products.Add(new Product { Name = $"Product {Guid.NewGuid()}" });
                await context.SaveChangesAsync(token);
            }
        );
    }
}
