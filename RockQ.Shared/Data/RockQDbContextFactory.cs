using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RockQ.Shared.Data;

public class RockQDbContextFactory : IDesignTimeDbContextFactory<RockQDbContext>
{
	public RockQDbContext CreateDbContext(string[] args)
	{
		var optionsBuilder = new DbContextOptionsBuilder<RockQDbContext>();
		optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=RockQ;Trusted_Connection=true");

		return new RockQDbContext(optionsBuilder.Options);
	}
}
