using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Polish text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackPl : ILanguagePack
{
    /// <summary>The Polish strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "pl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Demo Blazor",
        [MyWebTreeDemoStrings.Tree] = "Drzewo",
        [MyWebTreeDemoStrings.FamilyTree] = "Drzewo genealogiczne",
        [MyWebTreeDemoStrings.ClickACard] = "Kliknij kartę, aby przeczytać o tej osobie i ustawić ją na środku drzewa.",
        [MyWebTreeDemoStrings.Theme] = "Motyw",
        [MyWebTreeDemoStrings.Auto] = "Automatyczny",
        [MyWebTreeDemoStrings.Light] = "Jasny",
        [MyWebTreeDemoStrings.Dark] = "Ciemny",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "Nazwiska wielkimi literami",
        [MyWebTreeDemoStrings.NewTree] = "Nowe drzewo",
        [MyWebTreeDemoStrings.ResetDemo] = "Resetuj demo",
        [MyWebTreeDemoStrings.ResetConfirm] = "To usuwa każde drzewo i ponownie wczytuje rodzinę Ward.",
        [MyWebTreeDemoStrings.Reset] = "Resetuj",
        [MyWebTreeDemoStrings.Cancel] = "Anuluj",
        [MyWebTreeDemoStrings.Loading] = "Wczytywanie rodziny…",
        [MyWebTreeDemoStrings.Language] = "Język",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "Coś poszło nie tak.",
        [MyWebTreeDemoStrings.Reload] = "Wczytaj ponownie",
        [MyWebTreeDemoStrings.CouldNotLoad] = "Nie udało się wczytać strony. Wczytaj ją ponownie i spróbuj jeszcze raz.",
        [MyWebTreeDemoStrings.NotFound] = "Nie znaleziono",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "Tej strony nie ma.",
    };
}