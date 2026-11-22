namespace MyWebTree.Data.MySql;

/// <summary>The MySQL database. Tables are prefixed, because a schema is a database there.</summary>
public class MyWebTreeDbContext(DbContextOptions<MyWebTreeDbContext> options) : MyWebTreeDbContextBase(options)
{
    /// <inheritdoc/>
    protected override bool SupportsSchemas => false;
}
