namespace MyWebTree.Data.Sqlite;

/// <summary>The SQLite database. Tables are prefixed, because SQLite has no schema.</summary>
public class MyWebTreeDbContext(DbContextOptions<MyWebTreeDbContext> options) : MyWebTreeDbContextBase(options)
{
    /// <inheritdoc/>
    protected override bool SupportsSchemas => false;
}
