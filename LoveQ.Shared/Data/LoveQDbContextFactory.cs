using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LoveQ.Shared.Data;

public class LoveQDbContextFactory : IDesignTimeDbContextFactory<LoveQDbContext>
{
	public LoveQDbContext CreateDbContext(string[] args)
	{
		var optionsBuilder = new DbContextOptionsBuilder<LoveQDbContext>();
		optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=LoveQ;Trusted_Connection=true");

		return new LoveQDbContext(optionsBuilder.Options);
	}
}
