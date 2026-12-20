using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Dutch text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackNl : ILanguagePack
{
    /// <summary>The Dutch strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "nl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "Die stamboom bestaat niet meer.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "De beschrijving is te lang.",
        [MyWebTreeServicesStrings.DuplicateIds] = "Twee personen kregen dezelfde id.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Geef de boom een naam.",
        [MyWebTreeServicesStrings.NameTooLong] = "Die naam is te lang.",
    };
}