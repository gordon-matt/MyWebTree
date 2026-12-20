using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Polish text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackPl : ILanguagePack
{
    /// <summary>The Polish strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "pl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "Tego drzewa genealogicznego już nie ma.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "Opis jest za długi.",
        [MyWebTreeServicesStrings.DuplicateIds] = "Dwie osoby dostały to samo id.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Nadaj drzewu nazwę.",
        [MyWebTreeServicesStrings.NameTooLong] = "Ta nazwa jest za długa.",
    };
}