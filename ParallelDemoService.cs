namespace EFCoreConcurrencyLabs;

public class ParallelDemoService(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    public async Task RunParallelTaskWhenAll(CancellationToken ct)
    {
        var tasks = new List<Task>();
        for (int i = 0; i < 5; i++)
        {
            tasks.Add(
                Task.Run(
                    async () =>
                    {
                        _context.Products.Add(new Product { Name = $"Product {Guid.NewGuid()}" });
                        await _context.SaveChangesAsync();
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
                _context.Products.Add(new Product { Name = $"Product {Guid.NewGuid()}" });
                await _context.SaveChangesAsync(token);
            }
        );
    }
}
