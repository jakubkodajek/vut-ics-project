using Microsoft.EntityFrameworkCore;

namespace TuneHub.DAL.Factories;

public class DbContextSqlLiteFactory : IDbContextFactory<TuneHubDbContext>
{
    private readonly DbContextOptions<TuneHubDbContext> _options;

    public DbContextSqlLiteFactory(string databaseName)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TuneHubDbContext>();
        optionsBuilder.UseSqlite($"Data Source={databaseName};Cache=Shared");

        _options = optionsBuilder.Options;
    }

    public TuneHubDbContext CreateDbContext() => new(_options);
}
