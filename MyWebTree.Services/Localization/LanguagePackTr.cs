using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Turkish text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackTr : ILanguagePack
{
    /// <summary>The Turkish strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "tr";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "Bu aile ağacı artık yok.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "Açıklama çok uzun.",
        [MyWebTreeServicesStrings.DuplicateIds] = "İki kişiye aynı id verildi.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Ağaca bir ad verin.",
        [MyWebTreeServicesStrings.NameTooLong] = "Bu ad çok uzun.",
    };
}