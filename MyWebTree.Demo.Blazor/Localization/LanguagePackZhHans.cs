using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Simplified Chinese text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackZhHans : ILanguagePack
{
    /// <summary>The Simplified Chinese strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "zh-Hans";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Blazor 演示",
        [MyWebTreeDemoStrings.Tree] = "树",
        [MyWebTreeDemoStrings.FamilyTree] = "家谱",
        [MyWebTreeDemoStrings.ClickACard] = "点击卡片即可阅读此人，并把此人放到树的中央。",
        [MyWebTreeDemoStrings.Theme] = "主题",
        [MyWebTreeDemoStrings.Auto] = "自动",
        [MyWebTreeDemoStrings.Light] = "浅色",
        [MyWebTreeDemoStrings.Dark] = "深色",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "姓氏大写",
        [MyWebTreeDemoStrings.NewTree] = "新树",
        [MyWebTreeDemoStrings.ResetDemo] = "重置演示",
        [MyWebTreeDemoStrings.ResetConfirm] = "这会删除每一棵树，并重新载入 Ward 家族。",
        [MyWebTreeDemoStrings.Reset] = "重置",
        [MyWebTreeDemoStrings.Cancel] = "取消",
        [MyWebTreeDemoStrings.Loading] = "正在载入家庭…",
        [MyWebTreeDemoStrings.Language] = "语言",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "出了点问题。",
        [MyWebTreeDemoStrings.Reload] = "重新载入",
        [MyWebTreeDemoStrings.CouldNotLoad] = "页面未能载入。请重新载入后再试。",
        [MyWebTreeDemoStrings.NotFound] = "未找到",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "那个页面不存在。",
    };
}