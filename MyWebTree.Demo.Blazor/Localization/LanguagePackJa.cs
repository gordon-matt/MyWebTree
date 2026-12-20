using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Japanese text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackJa : ILanguagePack
{
    /// <summary>The Japanese strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ja";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Blazor デモ",
        [MyWebTreeDemoStrings.Tree] = "ツリー",
        [MyWebTreeDemoStrings.FamilyTree] = "家系図",
        [MyWebTreeDemoStrings.ClickACard] = "カードをクリックするとその人を読み、ツリーの中央に置けます。",
        [MyWebTreeDemoStrings.Theme] = "テーマ",
        [MyWebTreeDemoStrings.Auto] = "自動",
        [MyWebTreeDemoStrings.Light] = "ライト",
        [MyWebTreeDemoStrings.Dark] = "ダーク",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "姓を大文字にする",
        [MyWebTreeDemoStrings.NewTree] = "新しいツリー",
        [MyWebTreeDemoStrings.ResetDemo] = "デモをリセット",
        [MyWebTreeDemoStrings.ResetConfirm] = "すべてのツリーを削除し、Ward 家を読み込み直します。",
        [MyWebTreeDemoStrings.Reset] = "リセット",
        [MyWebTreeDemoStrings.Cancel] = "キャンセル",
        [MyWebTreeDemoStrings.Loading] = "家族を読み込んでいます…",
        [MyWebTreeDemoStrings.Language] = "言語",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "問題が起きました。",
        [MyWebTreeDemoStrings.Reload] = "再読み込み",
        [MyWebTreeDemoStrings.CouldNotLoad] = "ページを読み込めませんでした。再読み込みしてもう一度試してください。",
        [MyWebTreeDemoStrings.NotFound] = "見つかりません",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "そのページはありません。",
    };
}