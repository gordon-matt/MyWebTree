using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>French (Canada) text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackFrCA : ILanguagePack
{
    /// <summary>The French (Canada) strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "fr-CA";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Démo Blazor",
        [MyWebTreeDemoStrings.Tree] = "Arbre",
        [MyWebTreeDemoStrings.FamilyTree] = "Arbre généalogique",
        [MyWebTreeDemoStrings.ClickACard] = "Cliquez sur une carte pour en savoir plus et placer la personne au centre de l'arbre généalogique.",
        [MyWebTreeDemoStrings.Theme] = "Thème",
        [MyWebTreeDemoStrings.Auto] = "Auto",
        [MyWebTreeDemoStrings.Light] = "Clair",
        [MyWebTreeDemoStrings.Dark] = "Sombre",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "Mettre les noms de famille en majuscules",
        [MyWebTreeDemoStrings.NewTree] = "Nouvel arbre",
        [MyWebTreeDemoStrings.ResetDemo] = "Réinitialiser la démo",
        [MyWebTreeDemoStrings.ResetConfirm] = "Cela supprime chaque arbre et recharge la famille Ward.",
        [MyWebTreeDemoStrings.Reset] = "Réinitialiser",
        [MyWebTreeDemoStrings.Cancel] = "Annuler",
        [MyWebTreeDemoStrings.Loading] = "Chargement de la famille…",
        [MyWebTreeDemoStrings.Language] = "Langue",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "Un problème est survenu.",
        [MyWebTreeDemoStrings.Reload] = "Recharger",
        [MyWebTreeDemoStrings.CouldNotLoad] = "La page n'a pas pu être chargée. Rechargez-la et essayez de nouveau.",
        [MyWebTreeDemoStrings.NotFound] = "Introuvable",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "Cette page n'existe pas.",
    };
}