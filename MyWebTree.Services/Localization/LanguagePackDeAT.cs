using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Austrian German text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackDeAT : ILanguagePack
{
    /// <summary>The Austrian German strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "de-AT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "Dieser Stammbaum ist nicht mehr vorhanden.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "Die Beschreibung ist zu lang.",
        [MyWebTreeServicesStrings.DuplicateIds] = "Zwei Personen haben dieselbe id erhalten.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Geben Sie dem Baum einen Namen.",
        [MyWebTreeServicesStrings.NameTooLong] = "Dieser Name ist zu lang.",
    };
}