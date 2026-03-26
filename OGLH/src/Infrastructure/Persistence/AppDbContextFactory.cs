using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace OGLH.Infrastructure.Persistence;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        
        // Use Npgsql for migrations
        optionsBuilder.UseNpgsql("Host=localhost;Database=oglh_db;Username=postgres;Password=root");

        return new AppDbContext(optionsBuilder.Options);
    }
}
