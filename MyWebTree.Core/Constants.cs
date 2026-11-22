namespace MyWebTree;

/// <summary>Schema, table, and length names the database and the component share.</summary>
public static class Constants
{
    /// <summary>Database schema for providers that support one (SQL Server and PostgreSQL).</summary>
    public const string Schema = "webtree";

    /// <summary>
    /// Prepended to every table name on providers without schemas. In MySQL a schema is a database,
    /// and SQLite has none, so the tables stay unqualified and are prefixed instead.
    /// </summary>
    public const string TablePrefix = "MyWebTree_";

    /// <summary>Kept apart from the host's <c>__EFMigrationsHistory</c> so both can share a database.</summary>
    public const string MigrationsHistoryTable = "__MyWebTreeMigrationsHistory";

    /// <summary>Unqualified table names. SQL Server and PostgreSQL put them in the webtree schema. MySQL and SQLite prefix them.</summary>
    public static class Tables
    {
        /// <summary>One row per family tree.</summary>
        public const string Trees = "Trees";
        /// <summary>One row per person.</summary>
        public const string People = "People";
        /// <summary>Spouse links. Parent links live in parent sets.</summary>
        public const string Relationships = "Relationships";
        /// <summary>One row per set of parents of one child.</summary>
        public const string ParentSets = "ParentSets";
        /// <summary>One row per parent in a set.</summary>
        public const string ParentSetMembers = "ParentSetMembers";
    }

    /// <summary>The longest value a column will store.</summary>
    public static class MaxLengths
    {
        /// <summary>The longest tree name, in characters.</summary>
        public const int TreeName = 120;
        /// <summary>The longest tree description, in characters.</summary>
        public const int Description = 500;
        /// <summary>The longest given names or family name, in characters.</summary>
        public const int PersonName = 200;
        /// <summary>The longest place name, in characters.</summary>
        public const int Place = 200;
        /// <summary>The same limit as <see cref="Place"/>.</summary>
        public const int BirthPlace = Place;
        /// <summary>The longest picture address, in characters.</summary>
        public const int AvatarUrl = 500;
        /// <summary>The longest notes, in characters.</summary>
        public const int Notes = 4000;
    }

    /// <summary>Values for the family tree's theme parameter.</summary>
    public static class Themes
    {
        /// <summary>A light surface.</summary>
        public const string Light = "light";
        /// <summary>A dark surface.</summary>
        public const string Dark = "dark";
        /// <summary>Follows the operating system's color scheme.</summary>
        public const string Auto = "auto";
        /// <summary>Uses the page's Bootstrap variables.</summary>
        public const string Bootstrap = "bootstrap";
    }

    /// <summary>Names a host can put in configuration to choose a database.</summary>
    public static class DatabaseProviders
    {
        /// <summary>MySQL. Tables are prefixed because a schema is a database.</summary>
        public const string MySql = "MySql";
        /// <summary>PostgreSQL. Tables live in the webtree schema.</summary>
        public const string Npgsql = "Npgsql";
        /// <summary>SQLite. Tables are prefixed because there is no schema.</summary>
        public const string Sqlite = "Sqlite";
        /// <summary>SQL Server. Tables live in the webtree schema.</summary>
        public const string SqlServer = "SqlServer";
    }
}
