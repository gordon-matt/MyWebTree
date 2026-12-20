using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Swedish text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackSv : ILanguagePack
{
    /// <summary>The Swedish strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "sv";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "Det släktträdet finns inte längre.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "Beskrivningen är för lång.",
        [MyWebTreeServicesStrings.DuplicateIds] = "Två personer fick samma id.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Ge trädet ett namn.",
        [MyWebTreeServicesStrings.NameTooLong] = "Det namnet är för långt.",
    };
}