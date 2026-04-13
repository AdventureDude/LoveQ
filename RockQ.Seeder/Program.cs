using Microsoft.EntityFrameworkCore;
using RockQ.Shared.Data;

namespace RockQ.Seeder;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("===========================================");
        Console.WriteLine("  RockQ Database Seeder");
        Console.WriteLine("===========================================");
        Console.WriteLine();

        var optionsBuilder = new DbContextOptionsBuilder<RockQDbContext>();
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=RockQ;Trusted_Connection=true");

        using var context = new RockQDbContext(optionsBuilder.Options);

        // Ensure database is created
        Console.WriteLine("Ensuring database exists...");
        await context.Database.EnsureCreatedAsync();

        // Seed data
        var seeder = new SeedDataService(context);

        // Look for seed-data.json in RockQ.Shared/Data directory
        var solutionDir = Directory.GetParent(Directory.GetCurrentDirectory())?.FullName;
        var seedDataPath = Path.Combine(solutionDir!, "RockQ.Shared", "Data", "seed-data.json");

        if (!File.Exists(seedDataPath))
        {
            Console.WriteLine($"ERROR: Could not find seed-data.json at: {seedDataPath}");
            Console.WriteLine("Please ensure the file exists in the RockQ.Shared/Data directory.");
            return;
        }

        Console.WriteLine($"Using seed data from: {seedDataPath}");
        Console.WriteLine();

        try
        {
            await seeder.SeedFromJsonAsync(seedDataPath);
            Console.WriteLine();
            Console.WriteLine("===========================================");
            Console.WriteLine("  ✓ Database seeded successfully!");
            Console.WriteLine("===========================================");
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine("===========================================");
            Console.WriteLine("  ✗ Error seeding database");
            Console.WriteLine("===========================================");
            Console.WriteLine(ex.Message);
            Console.WriteLine(ex.StackTrace);
        }
    }
}

