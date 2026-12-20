using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Austrian German text for the demo host.</summary>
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
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Blazor-Demo",
        [MyWebTreeDemoStrings.Tree] = "Baum",
        [MyWebTreeDemoStrings.FamilyTree] = "Stammbaum",
        [MyWebTreeDemoStrings.ClickACard] = "Klicken Sie auf eine Karte, um mehr zu lesen und die Person in die Mitte zu rücken.",
        [MyWebTreeDemoStrings.Theme] = "Thema",
        [MyWebTreeDemoStrings.Auto] = "Automatisch",
        [MyWebTreeDemoStrings.Light] = "Hell",
        [MyWebTreeDemoStrings.Dark] = "Dunkel",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "Familiennamen großschreiben",
        [MyWebTreeDemoStrings.NewTree] = "Neuer Baum",
        [MyWebTreeDemoStrings.ResetDemo] = "Demo zurücksetzen",
        [MyWebTreeDemoStrings.ResetConfirm] = "Damit werden alle Bäume gelöscht und die Familie Ward noch einmal geladen.",
        [MyWebTreeDemoStrings.Reset] = "Zurücksetzen",
        [MyWebTreeDemoStrings.Cancel] = "Abbrechen",
        [MyWebTreeDemoStrings.Loading] = "Familie wird geladen…",
        [MyWebTreeDemoStrings.Language] = "Sprache",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "Etwas ist schiefgelaufen.",
        [MyWebTreeDemoStrings.Reload] = "Neu laden",
        [MyWebTreeDemoStrings.CouldNotLoad] = "Die Seite konnte nicht geladen werden. Laden Sie sie neu und versuchen Sie es noch einmal.",
        [MyWebTreeDemoStrings.NotFound] = "Nicht gefunden",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "Diese Seite gibt es nicht.",
    };
}