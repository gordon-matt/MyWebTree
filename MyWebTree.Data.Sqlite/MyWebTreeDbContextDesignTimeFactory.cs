using Microsoft.EntityFrameworkCore.Design;

namespace MyWebTree.Data.Sqlite;

/// <summary>Used by <c>dotnet ef</c> so migrations can be generated without a host application.</summary>
public class MyWebTreeDbContextDesignTimeFactory : IDesignTimeDbContextFactory<MyWebTreeDbContext>
{
    /// <summary>Opens a local SQLite file named for design-time migrations. <paramref name="args"/> is ignored.</summary>
    /// <param name="args">Ignored.</param>
    /// <returns>A context aimed at that file.</returns>
    public MyWebTreeDbContext CreateDbContext(string[] args) =>
        new(MyWebTreeDbContextFactory.BuildOptions("Data Source=mywebtree_design.db"));
}
