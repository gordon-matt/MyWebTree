namespace MyWebTree.Data;

/// <summary>
/// The tables every MyWebTree database shares. SQL Server and PostgreSQL keep them in the webtree schema.
/// MySQL and SQLite prefix the table names instead.
/// </summary>
public abstract class MyWebTreeDbContextBase(DbContextOptions options) : DbContext(options)
{
    /// <summary>One row per family tree.</summary>
    public DbSet<FamilyTree> Trees => Set<FamilyTree>();

    /// <summary>One row per person.</summary>
    public DbSet<Person> People => Set<Person>();

    /// <summary>Spouse links. Parent links live in <see cref="ParentSets"/>.</summary>
    public DbSet<PersonRelationship> Relationships => Set<PersonRelationship>();

    /// <summary>One row per set of parents of one child.</summary>
    public DbSet<ParentSet> ParentSets => Set<ParentSet>();

    /// <summary>One row per parent in a set.</summary>
    public DbSet<ParentSetMember> ParentSetMembers => Set<ParentSetMember>();

    /// <summary>
    /// Whether the provider can hold the tables in <see cref="Constants.Schema"/>. Providers where a
    /// schema is a database (MySQL) or does not exist (SQLite) return <see langword="false"/>, and
    /// get <see cref="Constants.TablePrefix"/> on every table name instead.
    /// </summary>
    protected virtual bool SupportsSchemas => true;

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(MyWebTreeDbContextBase).Assembly);

        if (SupportsSchemas)
        {
            builder.HasDefaultSchema(Constants.Schema);
            return;
        }

        builder.Model.SetDefaultSchema(null);

        foreach (var entityType in builder.Model.GetEntityTypes().Where(e => e.BaseType is null))
        {
            if (entityType.GetTableName() is not { } tableName)
            {
                continue;
            }

            entityType.SetSchema(null);
            entityType.SetTableName($"{Constants.TablePrefix}{tableName}");
        }
    }
}
