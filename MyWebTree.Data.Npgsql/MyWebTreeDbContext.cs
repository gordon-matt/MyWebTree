namespace MyWebTree.Data.Npgsql;

/// <summary>The PostgreSQL database. Tables live in the webtree schema.</summary>
public class MyWebTreeDbContext(DbContextOptions<MyWebTreeDbContext> options) : MyWebTreeDbContextBase(options);
