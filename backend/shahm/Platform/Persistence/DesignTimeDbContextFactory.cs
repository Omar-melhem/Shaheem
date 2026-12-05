using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Shahm.Platform.Persistence;

/// <summary>
/// Used only by <c>dotnet ef</c>. Generating migrations or SQL scripts needs no live database; the
/// connection for <c>database update</c> is passed explicitly with <c>--connection</c>.
/// </summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ShahmDbContext>
{
    public ShahmDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("SHAHM_DESIGN_CONNECTION") ?? "Host=localhost;Database=shahm_design";
        var options = new DbContextOptionsBuilder<ShahmDbContext>()
            .UseNpgsql(connection, o => o.MigrationsHistoryTable("__ef_migrations_history", "system").UseNetTopologySuite())
            .UseSnakeCaseNamingConvention()
            .ConfigureWarnings(w => w.Ignore(CoreEventId.MappedPropertyIgnoredWarning))
            .Options;
        return new ShahmDbContext(options);
    }
}
