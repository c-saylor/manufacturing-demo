using ManufacturingDemo.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingDemo.Tests;

// Gives each test its own empty in-memory database with the 5 seeded machines
public class TestDbContextFactory : IDbContextFactory<ManufacturingDbContext>
{
    private readonly DbContextOptions<ManufacturingDbContext> _options;

    public TestDbContextFactory()
    {
        _options = new DbContextOptionsBuilder<ManufacturingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var db = CreateDbContext();
        db.Database.EnsureCreated(); // applies the HasData seed
    }

    public ManufacturingDbContext CreateDbContext() => new(_options);
}