using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>German (Germany) text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackDeDE : ILanguagePack
{
    /// <summary>The German (Germany) strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "de-DE";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "Dieser Stammbaum existiert nicht mehr.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "Die Beschreibung ist zu lang.",
        [MyWebTreeServicesStrings.DuplicateIds] = "Zwei Personen haben dieselbe id erhalten.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Geben Sie dem Baum einen Namen.",
        [MyWebTreeServicesStrings.NameTooLong] = "Dieser Name ist zu lang.",
    };
}