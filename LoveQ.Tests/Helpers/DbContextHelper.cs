using Microsoft.EntityFrameworkCore;

namespace LoveQ.Tests.Helpers;

/// <summary>
/// Creates a fresh in-memory LoveQDbContext for each test.
/// Each call gets a unique database name so tests are fully isolated.
/// </summary>
public static class DbContextHelper
{
    public static LoveQDbContext CreateContext(string? dbName = null)
    {
        var options = new DbContextOptionsBuilder<LoveQDbContext>()
            .UseInMemoryDatabase(dbName ?? Guid.NewGuid().ToString())
            .Options;

        return new LoveQDbContext(options);
    }

    public static IDbContextFactory<LoveQDbContext> CreateFactory(string? dbName = null)
    {
        // Share the same DB name so factory instances see the same data.
        var name = dbName ?? Guid.NewGuid().ToString();
        return new TestDbContextFactory(name);
    }

    private sealed class TestDbContextFactory(string dbName)
        : IDbContextFactory<LoveQDbContext>
    {
        public LoveQDbContext CreateDbContext() => CreateContext(dbName);
        public Task<LoveQDbContext> CreateDbContextAsync(
            CancellationToken ct = default) =>
            Task.FromResult(CreateContext(dbName));
    }
}
