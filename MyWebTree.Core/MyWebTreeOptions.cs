namespace MyWebTree;

/// <summary>Whether the database is migrated and seeded when the application starts.</summary>
public sealed class MyWebTreeOptions
{
    /// <summary>The configuration section these options bind from.</summary>
    public const string SectionName = "MyWebTree";

    /// <summary>Applies migrations when the host starts.</summary>
    public bool AutoMigrate { get; set; } = true;

    /// <summary>Creates the sample Ward family when the database has no trees yet.</summary>
    public bool SeedSample { get; set; }
}
