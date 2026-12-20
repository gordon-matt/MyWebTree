using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Indonesian text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackId : ILanguagePack
{
    /// <summary>The Indonesian strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "id";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Demo Blazor",
        [MyWebTreeDemoStrings.Tree] = "Pohon",
        [MyWebTreeDemoStrings.FamilyTree] = "Pohon keluarga",
        [MyWebTreeDemoStrings.ClickACard] = "Klik kartu untuk membaca tentang orang itu dan menempatkannya di tengah pohon.",
        [MyWebTreeDemoStrings.Theme] = "Tema",
        [MyWebTreeDemoStrings.Auto] = "Otomatis",
        [MyWebTreeDemoStrings.Light] = "Terang",
        [MyWebTreeDemoStrings.Dark] = "Gelap",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "Nama keluarga dengan huruf kapital",
        [MyWebTreeDemoStrings.NewTree] = "Pohon baru",
        [MyWebTreeDemoStrings.ResetDemo] = "Atur ulang demo",
        [MyWebTreeDemoStrings.ResetConfirm] = "Ini menghapus setiap pohon dan memuat lagi keluarga Ward.",
        [MyWebTreeDemoStrings.Reset] = "Atur ulang",
        [MyWebTreeDemoStrings.Cancel] = "Batal",
        [MyWebTreeDemoStrings.Loading] = "Memuat keluarga…",
        [MyWebTreeDemoStrings.Language] = "Bahasa",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "Terjadi kesalahan.",
        [MyWebTreeDemoStrings.Reload] = "Muat ulang",
        [MyWebTreeDemoStrings.CouldNotLoad] = "Halaman tidak dapat dimuat. Muat ulang dan coba lagi.",
        [MyWebTreeDemoStrings.NotFound] = "Tidak ditemukan",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "Halaman itu tidak ada.",
    };
}