using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Italian text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackIt : ILanguagePack
{
    /// <summary>The Italian strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "it";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Demo Blazor",
        [MyWebTreeDemoStrings.Tree] = "Albero",
        [MyWebTreeDemoStrings.FamilyTree] = "Albero genealogico",
        [MyWebTreeDemoStrings.ClickACard] = "Fai clic su una scheda per leggere di quella persona e metterla al centro dell'albero.",
        [MyWebTreeDemoStrings.Theme] = "Tema",
        [MyWebTreeDemoStrings.Auto] = "Automatico",
        [MyWebTreeDemoStrings.Light] = "Chiaro",
        [MyWebTreeDemoStrings.Dark] = "Scuro",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "Cognomi in maiuscolo",
        [MyWebTreeDemoStrings.NewTree] = "Nuovo albero",
        [MyWebTreeDemoStrings.ResetDemo] = "Reimposta la demo",
        [MyWebTreeDemoStrings.ResetConfirm] = "Questo elimina ogni albero e ricarica la famiglia Ward.",
        [MyWebTreeDemoStrings.Reset] = "Reimposta",
        [MyWebTreeDemoStrings.Cancel] = "Annulla",
        [MyWebTreeDemoStrings.Loading] = "Caricamento della famiglia…",
        [MyWebTreeDemoStrings.Language] = "Lingua",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "Qualcosa è andato storto.",
        [MyWebTreeDemoStrings.Reload] = "Ricarica",
        [MyWebTreeDemoStrings.CouldNotLoad] = "Impossibile caricare la pagina. Ricaricala e riprova.",
        [MyWebTreeDemoStrings.NotFound] = "Non trovato",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "Quella pagina non esiste.",
    };
}