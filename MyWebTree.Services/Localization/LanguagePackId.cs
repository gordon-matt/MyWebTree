using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Indonesian text for stored-tree messages.</summary>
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
        [MyWebTreeServicesStrings.TreeGone] = "Pohon keluarga itu sudah tidak ada.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "Deskripsi terlalu panjang.",
        [MyWebTreeServicesStrings.DuplicateIds] = "Dua orang diberi id yang sama.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Beri pohon itu sebuah nama.",
        [MyWebTreeServicesStrings.NameTooLong] = "Nama itu terlalu panjang.",
    };
}