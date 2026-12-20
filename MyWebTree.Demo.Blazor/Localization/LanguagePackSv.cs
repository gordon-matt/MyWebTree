using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Swedish text for the demo host.</summary>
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
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Blazor-demo",
        [MyWebTreeDemoStrings.Tree] = "Träd",
        [MyWebTreeDemoStrings.FamilyTree] = "Släktträd",
        [MyWebTreeDemoStrings.ClickACard] = "Klicka på ett kort för att läsa om personen och sätta hen i mitten av trädet.",
        [MyWebTreeDemoStrings.Theme] = "Tema",
        [MyWebTreeDemoStrings.Auto] = "Automatiskt",
        [MyWebTreeDemoStrings.Light] = "Ljust",
        [MyWebTreeDemoStrings.Dark] = "Mörkt",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "Efternamn med versaler",
        [MyWebTreeDemoStrings.NewTree] = "Nytt träd",
        [MyWebTreeDemoStrings.ResetDemo] = "Återställ demon",
        [MyWebTreeDemoStrings.ResetConfirm] = "Det här tar bort varje träd och läser in familjen Ward igen.",
        [MyWebTreeDemoStrings.Reset] = "Återställ",
        [MyWebTreeDemoStrings.Cancel] = "Avbryt",
        [MyWebTreeDemoStrings.Loading] = "Läser in familjen…",
        [MyWebTreeDemoStrings.Language] = "Språk",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "Något gick fel.",
        [MyWebTreeDemoStrings.Reload] = "Läs in igen",
        [MyWebTreeDemoStrings.CouldNotLoad] = "Sidan kunde inte läsas in. Läs in den igen och försök på nytt.",
        [MyWebTreeDemoStrings.NotFound] = "Hittades inte",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "Den sidan finns inte.",
    };
}