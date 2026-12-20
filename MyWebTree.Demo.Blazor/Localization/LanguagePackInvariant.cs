using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>
/// English text shipped with the demo. The culture is invariant, so it is the fallback
/// when a request culture has no translation.
/// </summary>
[LocalizePack]
public sealed class LanguagePackInvariant : ILanguagePack
{
    /// <summary>The invariant strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Blazor demo",
        [MyWebTreeDemoStrings.Tree] = "Tree",
        [MyWebTreeDemoStrings.FamilyTree] = "Family tree",
        [MyWebTreeDemoStrings.ClickACard] = "Click a card to read about them and put them at the center of the tree.",
        [MyWebTreeDemoStrings.Theme] = "Theme",
        [MyWebTreeDemoStrings.Auto] = "Auto",
        [MyWebTreeDemoStrings.Light] = "Light",
        [MyWebTreeDemoStrings.Dark] = "Dark",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "Capitalize family names",
        [MyWebTreeDemoStrings.NewTree] = "New tree",
        [MyWebTreeDemoStrings.ResetDemo] = "Reset demo",
        [MyWebTreeDemoStrings.ResetConfirm] = "This deletes every tree and loads the Ward family again.",
        [MyWebTreeDemoStrings.Reset] = "Reset",
        [MyWebTreeDemoStrings.Cancel] = "Cancel",
        [MyWebTreeDemoStrings.Loading] = "Loading the family…",
        [MyWebTreeDemoStrings.Language] = "Language",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "Something went wrong.",
        [MyWebTreeDemoStrings.Reload] = "Reload",
        [MyWebTreeDemoStrings.CouldNotLoad] = "The page couldn't be loaded. Reload it and try again.",
        [MyWebTreeDemoStrings.NotFound] = "Not found",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "That page doesn't exist.",
    };
}
