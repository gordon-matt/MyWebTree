using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Japanese text for stored-tree messages.</summary>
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
        [MyWebTreeServicesStrings.TreeGone] = "その家系図はもうありません。",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "説明が長すぎます。",
        [MyWebTreeServicesStrings.DuplicateIds] = "二人に同じ id が付きました。",
        [MyWebTreeServicesStrings.GiveTreeAName] = "ツリーに名前を付けてください。",
        [MyWebTreeServicesStrings.NameTooLong] = "その名前は長すぎます。",
    };
}