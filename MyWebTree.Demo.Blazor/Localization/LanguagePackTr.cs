using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Turkish text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackTr : ILanguagePack
{
    /// <summary>The Turkish strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "tr";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Blazor demosu",
        [MyWebTreeDemoStrings.Tree] = "Ağaç",
        [MyWebTreeDemoStrings.FamilyTree] = "Aile ağacı",
        [MyWebTreeDemoStrings.ClickACard] = "Bir karta tıklayarak kişiyi okuyun ve ağacın ortasına alın.",
        [MyWebTreeDemoStrings.Theme] = "Tema",
        [MyWebTreeDemoStrings.Auto] = "Otomatik",
        [MyWebTreeDemoStrings.Light] = "Açık",
        [MyWebTreeDemoStrings.Dark] = "Koyu",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "Soyadlarını büyük harfle yaz",
        [MyWebTreeDemoStrings.NewTree] = "Yeni ağaç",
        [MyWebTreeDemoStrings.ResetDemo] = "Demoyu sıfırla",
        [MyWebTreeDemoStrings.ResetConfirm] = "Bu, her ağacı siler ve Ward ailesini yeniden yükler.",
        [MyWebTreeDemoStrings.Reset] = "Sıfırla",
        [MyWebTreeDemoStrings.Cancel] = "İptal",
        [MyWebTreeDemoStrings.Loading] = "Aile yükleniyor…",
        [MyWebTreeDemoStrings.Language] = "Dil",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "Bir şeyler ters gitti.",
        [MyWebTreeDemoStrings.Reload] = "Yeniden yükle",
        [MyWebTreeDemoStrings.CouldNotLoad] = "Sayfa yüklenemedi. Yeniden yükleyip tekrar deneyin.",
        [MyWebTreeDemoStrings.NotFound] = "Bulunamadı",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "Bu sayfa yok.",
    };
}