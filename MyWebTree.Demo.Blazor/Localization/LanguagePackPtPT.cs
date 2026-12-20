using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Portuguese (Portugal) text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackPtPT : ILanguagePack
{
    /// <summary>The Portuguese (Portugal) strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "pt-PT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Demo Blazor",
        [MyWebTreeDemoStrings.Tree] = "Árvore",
        [MyWebTreeDemoStrings.FamilyTree] = "Árvore genealógica",
        [MyWebTreeDemoStrings.ClickACard] = "Clique num cartão para ler sobre a pessoa e colocá-la no centro da árvore.",
        [MyWebTreeDemoStrings.Theme] = "Tema",
        [MyWebTreeDemoStrings.Auto] = "Automático",
        [MyWebTreeDemoStrings.Light] = "Claro",
        [MyWebTreeDemoStrings.Dark] = "Escuro",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "Apelidos em maiúsculas",
        [MyWebTreeDemoStrings.NewTree] = "Nova árvore",
        [MyWebTreeDemoStrings.ResetDemo] = "Repor a demo",
        [MyWebTreeDemoStrings.ResetConfirm] = "Isto elimina todas as árvores e volta a carregar a família Ward.",
        [MyWebTreeDemoStrings.Reset] = "Repor",
        [MyWebTreeDemoStrings.Cancel] = "Cancelar",
        [MyWebTreeDemoStrings.Loading] = "A carregar a família…",
        [MyWebTreeDemoStrings.Language] = "Idioma",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "Algo correu mal.",
        [MyWebTreeDemoStrings.Reload] = "Recarregar",
        [MyWebTreeDemoStrings.CouldNotLoad] = "Não foi possível carregar a página. Recarregue-a e tente novamente.",
        [MyWebTreeDemoStrings.NotFound] = "Não encontrado",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "Essa página não existe.",
    };
}