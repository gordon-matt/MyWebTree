namespace MyWebTree.Data.Sql;

/// <summary>The SQL Server database. Tables live in the webtree schema.</summary>
public class MyWebTreeDbContext(DbContextOptions<MyWebTreeDbContext> options) : MyWebTreeDbContextBase(options);
