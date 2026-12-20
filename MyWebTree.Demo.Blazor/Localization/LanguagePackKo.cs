using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Korean text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackKo : ILanguagePack
{
    /// <summary>The Korean strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ko";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Blazor 데모",
        [MyWebTreeDemoStrings.Tree] = "나무",
        [MyWebTreeDemoStrings.FamilyTree] = "가족 나무",
        [MyWebTreeDemoStrings.ClickACard] = "카드를 눌러 그 사람을 읽고 나무의 가운데에 두세요.",
        [MyWebTreeDemoStrings.Theme] = "테마",
        [MyWebTreeDemoStrings.Auto] = "자동",
        [MyWebTreeDemoStrings.Light] = "밝게",
        [MyWebTreeDemoStrings.Dark] = "어둡게",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "성을 대문자로",
        [MyWebTreeDemoStrings.NewTree] = "새 나무",
        [MyWebTreeDemoStrings.ResetDemo] = "데모 재설정",
        [MyWebTreeDemoStrings.ResetConfirm] = "모든 나무를 지우고 Ward 가족을 다시 불러옵니다.",
        [MyWebTreeDemoStrings.Reset] = "재설정",
        [MyWebTreeDemoStrings.Cancel] = "취소",
        [MyWebTreeDemoStrings.Loading] = "가족을 불러오는 중…",
        [MyWebTreeDemoStrings.Language] = "언어",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "문제가 생겼습니다.",
        [MyWebTreeDemoStrings.Reload] = "다시 불러오기",
        [MyWebTreeDemoStrings.CouldNotLoad] = "페이지를 불러오지 못했습니다. 다시 불러온 뒤 다시 시도하세요.",
        [MyWebTreeDemoStrings.NotFound] = "찾을 수 없음",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "그 페이지는 없습니다.",
    };
}