namespace MyWebTree.Services.Localization;

/// <summary>
/// Catalog keys for stored-tree messages. Each value is a key, not the English text.
/// The invariant text lives in <see cref="LanguagePackInvariant"/>.
/// </summary>
public static class MyWebTreeServicesStrings
{
    /// <summary>Key prefix. The value is <c>MyWebTree.Services/</c>.</summary>
    public const string Prefix = "MyWebTree.Services/";

    /// <summary>Catalog key <c>MyWebTree.Services/TreeGone</c>.</summary>
    public const string TreeGone = Prefix + "TreeGone";

    /// <summary>Catalog key <c>MyWebTree.Services/DescriptionTooLong</c>.</summary>
    public const string DescriptionTooLong = Prefix + "DescriptionTooLong";

    /// <summary>Catalog key <c>MyWebTree.Services/DuplicateIds</c>.</summary>
    public const string DuplicateIds = Prefix + "DuplicateIds";

    /// <summary>Catalog key <c>MyWebTree.Services/GiveTreeAName</c>.</summary>
    public const string GiveTreeAName = Prefix + "GiveTreeAName";

    /// <summary>Catalog key <c>MyWebTree.Services/NameTooLong</c>.</summary>
    public const string NameTooLong = Prefix + "NameTooLong";
}
