using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Portuguese (Brazil) text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackPtBR : ILanguagePack
{
    /// <summary>The Portuguese (Brazil) strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "pt-BR";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Demo Blazor",
        [MyWebTreeDemoStrings.Tree] = "Árvore",
        [MyWebTreeDemoStrings.FamilyTree] = "Árvore genealógica",
        [MyWebTreeDemoStrings.ClickACard] = "Clique em um cartão para ler sobre a pessoa e colocá-la no centro da árvore.",
        [MyWebTreeDemoStrings.Theme] = "Tema",
        [MyWebTreeDemoStrings.Auto] = "Automático",
        [MyWebTreeDemoStrings.Light] = "Claro",
        [MyWebTreeDemoStrings.Dark] = "Escuro",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "Sobrenomes em maiúsculas",
        [MyWebTreeDemoStrings.NewTree] = "Nova árvore",
        [MyWebTreeDemoStrings.ResetDemo] = "Redefinir a demo",
        [MyWebTreeDemoStrings.ResetConfirm] = "Isso exclui todas as árvores e carrega de novo a família Ward.",
        [MyWebTreeDemoStrings.Reset] = "Redefinir",
        [MyWebTreeDemoStrings.Cancel] = "Cancelar",
        [MyWebTreeDemoStrings.Loading] = "Carregando a família…",
        [MyWebTreeDemoStrings.Language] = "Idioma",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "Algo deu errado.",
        [MyWebTreeDemoStrings.Reload] = "Recarregar",
        [MyWebTreeDemoStrings.CouldNotLoad] = "Não foi possível carregar a página. Recarregue e tente de novo.",
        [MyWebTreeDemoStrings.NotFound] = "Não encontrado",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "Essa página não existe.",
    };
}