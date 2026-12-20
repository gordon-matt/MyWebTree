using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Traditional Chinese text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackZhHant : ILanguagePack
{
    /// <summary>The Traditional Chinese strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "zh-Hant";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Blazor 演示",
        [MyWebTreeDemoStrings.Tree] = "樹",
        [MyWebTreeDemoStrings.FamilyTree] = "家譜",
        [MyWebTreeDemoStrings.ClickACard] = "點擊卡片即可閱讀此人，並把此人放到樹的中央。",
        [MyWebTreeDemoStrings.Theme] = "主題",
        [MyWebTreeDemoStrings.Auto] = "自動",
        [MyWebTreeDemoStrings.Light] = "淺色",
        [MyWebTreeDemoStrings.Dark] = "深色",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "姓氏大寫",
        [MyWebTreeDemoStrings.NewTree] = "新樹",
        [MyWebTreeDemoStrings.ResetDemo] = "重置演示",
        [MyWebTreeDemoStrings.ResetConfirm] = "這會刪除每一棵樹，並重新載入 Ward 家族。",
        [MyWebTreeDemoStrings.Reset] = "重置",
        [MyWebTreeDemoStrings.Cancel] = "取消",
        [MyWebTreeDemoStrings.Loading] = "正在載入家庭…",
        [MyWebTreeDemoStrings.Language] = "語言",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "出了點問題。",
        [MyWebTreeDemoStrings.Reload] = "重新載入",
        [MyWebTreeDemoStrings.CouldNotLoad] = "頁面未能載入。請重新載入後再試。",
        [MyWebTreeDemoStrings.NotFound] = "未找到",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "那個頁面不存在。",
    };
}