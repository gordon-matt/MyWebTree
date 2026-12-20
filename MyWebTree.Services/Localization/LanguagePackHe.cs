using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Hebrew text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackHe : ILanguagePack
{
    /// <summary>The Hebrew strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "he";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "עץ המשפחה הזה כבר לא קיים.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "התיאור ארוך מדי.",
        [MyWebTreeServicesStrings.DuplicateIds] = "שני אנשים קיבלו את אותו id.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "תנו לעץ שם.",
        [MyWebTreeServicesStrings.NameTooLong] = "השם הזה ארוך מדי.",
    };
}