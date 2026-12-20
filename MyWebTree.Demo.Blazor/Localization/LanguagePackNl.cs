using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Dutch text for the demo host.</summary>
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
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Blazor-demo",
        [MyWebTreeDemoStrings.Tree] = "Boom",
        [MyWebTreeDemoStrings.FamilyTree] = "Stamboom",
        [MyWebTreeDemoStrings.ClickACard] = "Klik op een kaart om meer te lezen en die persoon in het midden te zetten.",
        [MyWebTreeDemoStrings.Theme] = "Thema",
        [MyWebTreeDemoStrings.Auto] = "Automatisch",
        [MyWebTreeDemoStrings.Light] = "Licht",
        [MyWebTreeDemoStrings.Dark] = "Donker",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "Achternamen in hoofdletters",
        [MyWebTreeDemoStrings.NewTree] = "Nieuwe boom",
        [MyWebTreeDemoStrings.ResetDemo] = "Demo herstellen",
        [MyWebTreeDemoStrings.ResetConfirm] = "Dit verwijdert elke boom en laadt de familie Ward opnieuw.",
        [MyWebTreeDemoStrings.Reset] = "Herstellen",
        [MyWebTreeDemoStrings.Cancel] = "Annuleren",
        [MyWebTreeDemoStrings.Loading] = "Familie wordt geladen…",
        [MyWebTreeDemoStrings.Language] = "Taal",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "Er ging iets mis.",
        [MyWebTreeDemoStrings.Reload] = "Opnieuw laden",
        [MyWebTreeDemoStrings.CouldNotLoad] = "De pagina kon niet worden geladen. Laad haar opnieuw en probeer het nog eens.",
        [MyWebTreeDemoStrings.NotFound] = "Niet gevonden",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "Die pagina bestaat niet.",
    };
}