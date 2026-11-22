using Microsoft.EntityFrameworkCore.Design;

namespace MyWebTree.Data.MySql;

/// <summary>Used by <c>dotnet ef</c> so migrations can be generated without a running MySQL server.</summary>
public class MyWebTreeDbContextDesignTimeFactory : IDesignTimeDbContextFactory<MyWebTreeDbContext>
{
    /// <summary>Opens a local MySQL database named for design-time migrations. <paramref name="args"/> is ignored.</summary>
    /// <param name="args">Ignored.</param>
    /// <returns>A context aimed at that database.</returns>
    public MyWebTreeDbContext CreateDbContext(string[] args) =>
        new(MyWebTreeDbContextFactory.BuildOptions(
            "Server=localhost;Database=mywebtree_design;User=root;Password=root"));
}
