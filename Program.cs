using EFCoreConcurrencyLabs;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register IDbContextFactory (Singleton/Scoped)
builder.Services.AddDbContextFactory<AppDbContext>(
    options => options.UseSqlite("Data Source=app.db"),
    ServiceLifetime.Singleton
);

builder.Services.AddScoped<ParallelDemoService>();
builder.Services.AddScoped<ParallelFixedService>();
builder.Services.AddScoped<ProductSummaryService>();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Ensure DB Created
    using var scope = app.Services.CreateScope();
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    ctx.Database.EnsureCreated();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
