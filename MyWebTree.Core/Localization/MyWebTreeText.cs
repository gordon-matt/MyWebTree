using Localize;
using Microsoft.Extensions.Localization;

namespace MyWebTree.Localization;

/// <summary>
/// Looks up catalog text for static graph rules, kinship labels, and result messages that cannot take a scoped localizer.
/// A missing key is returned unchanged.
/// </summary>
public static class MyWebTreeText
{
    private static readonly IStringLocalizer Packs = new LanguagePackLocalizer([]);

    /// <summary>Localizes a catalog key for the current UI culture.</summary>
    /// <param name="key">A catalog key.</param>
    /// <returns>The text for the current culture.</returns>
    public static string Text(string key) => Packs[key];

    /// <summary>Localizes a catalog key and fills its placeholders.</summary>
    /// <param name="key">A catalog key.</param>
    /// <param name="arguments">Placeholder values.</param>
    /// <returns>The formatted text.</returns>
    public static string Format(string key, params object[] arguments) => Packs[key, arguments];
}
