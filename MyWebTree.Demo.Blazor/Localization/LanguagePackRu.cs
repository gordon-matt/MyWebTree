using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Russian text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackRu : ILanguagePack
{
    /// <summary>The Russian strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ru";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Демо Blazor",
        [MyWebTreeDemoStrings.Tree] = "Дерево",
        [MyWebTreeDemoStrings.FamilyTree] = "Семейное дерево",
        [MyWebTreeDemoStrings.ClickACard] = "Нажмите карточку, чтобы прочитать о человеке и поставить его в центр дерева.",
        [MyWebTreeDemoStrings.Theme] = "Тема",
        [MyWebTreeDemoStrings.Auto] = "Авто",
        [MyWebTreeDemoStrings.Light] = "Светлая",
        [MyWebTreeDemoStrings.Dark] = "Тёмная",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "Фамилии заглавными буквами",
        [MyWebTreeDemoStrings.NewTree] = "Новое дерево",
        [MyWebTreeDemoStrings.ResetDemo] = "Сбросить демо",
        [MyWebTreeDemoStrings.ResetConfirm] = "Это удаляет все деревья и снова загружает семью Ward.",
        [MyWebTreeDemoStrings.Reset] = "Сбросить",
        [MyWebTreeDemoStrings.Cancel] = "Отмена",
        [MyWebTreeDemoStrings.Loading] = "Загрузка семьи…",
        [MyWebTreeDemoStrings.Language] = "Язык",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "Что-то пошло не так.",
        [MyWebTreeDemoStrings.Reload] = "Перезагрузить",
        [MyWebTreeDemoStrings.CouldNotLoad] = "Не удалось загрузить страницу. Перезагрузите её и попробуйте снова.",
        [MyWebTreeDemoStrings.NotFound] = "Не найдено",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "Такой страницы нет.",
    };
}