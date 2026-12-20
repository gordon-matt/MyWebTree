using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Spanish (Mexico) text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackEsMX : ILanguagePack
{
    /// <summary>The Spanish (Mexico) strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "es-MX";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Demo de Blazor",
        [MyWebTreeDemoStrings.Tree] = "Árbol",
        [MyWebTreeDemoStrings.FamilyTree] = "Árbol familiar",
        [MyWebTreeDemoStrings.ClickACard] = "Haz clic en una tarjeta para leer sobre esa persona y ponerla en el centro del árbol.",
        [MyWebTreeDemoStrings.Theme] = "Tema",
        [MyWebTreeDemoStrings.Auto] = "Automático",
        [MyWebTreeDemoStrings.Light] = "Claro",
        [MyWebTreeDemoStrings.Dark] = "Oscuro",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "Poner los apellidos en mayúsculas",
        [MyWebTreeDemoStrings.NewTree] = "Árbol nuevo",
        [MyWebTreeDemoStrings.ResetDemo] = "Restablecer la demo",
        [MyWebTreeDemoStrings.ResetConfirm] = "Esto borra todos los árboles y vuelve a cargar la familia Ward.",
        [MyWebTreeDemoStrings.Reset] = "Restablecer",
        [MyWebTreeDemoStrings.Cancel] = "Cancelar",
        [MyWebTreeDemoStrings.Loading] = "Cargando la familia…",
        [MyWebTreeDemoStrings.Language] = "Idioma",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "Algo salió mal.",
        [MyWebTreeDemoStrings.Reload] = "Volver a cargar",
        [MyWebTreeDemoStrings.CouldNotLoad] = "No se pudo cargar la página. Cárguela otra vez e intente de nuevo.",
        [MyWebTreeDemoStrings.NotFound] = "No encontrado",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "Esa página no existe.",
    };
}