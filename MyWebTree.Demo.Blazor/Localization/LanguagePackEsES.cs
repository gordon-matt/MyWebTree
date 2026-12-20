using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Spanish (Spain) text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackEsES : ILanguagePack
{
    /// <summary>The Spanish (Spain) strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "es-ES";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Demo de Blazor",
        [MyWebTreeDemoStrings.Tree] = "Árbol",
        [MyWebTreeDemoStrings.FamilyTree] = "Árbol familiar",
        [MyWebTreeDemoStrings.ClickACard] = "Pulse una tarjeta para leer sobre esa persona y ponerla en el centro del árbol.",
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
        [MyWebTreeDemoStrings.CouldNotLoad] = "No se pudo cargar la página. Vuelva a cargarla e inténtelo de nuevo.",
        [MyWebTreeDemoStrings.NotFound] = "No encontrado",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "Esa página no existe.",
    };
}