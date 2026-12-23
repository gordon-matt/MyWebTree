namespace MyWebTree.Data.MySql;

/// <summary>Opens the MySQL database. Tables are prefixed, and the migration history table is not put in a schema.</summary>
public class MyWebTreeDbContextFactory(string connectionString, string? serverVersion = null) : IMyWebTreeDbContextFactory
{
    private DbContextOptions<MyWebTreeDbContext> Options => field ??= BuildOptions(connectionString, serverVersion);

    /// <inheritdoc />
    public string ProviderName => Constants.DatabaseProviders.MySql;

    /// <inheritdoc />
    public DbContext GetContext() => new MyWebTreeDbContext(Options);

    /// <inheritdoc />
    public DbContext GetContext(string connectionString) => new MyWebTreeDbContext(BuildOptions(connectionString, serverVersion));

    internal static DbContextOptions<MyWebTreeDbContext> BuildOptions(string connectionString, string? serverVersion = null)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MyWebTreeDbContext>();

        optionsBuilder.UseMySql(connectionString, MySqlServerVersions.Resolve(serverVersion), mySql => mySql
            .MigrationsAssembly(typeof(MyWebTreeDbContext).Assembly.GetName().Name)
            .MigrationsHistoryTable(Constants.MigrationsHistoryTable));

        return optionsBuilder.Options;
    }
}
