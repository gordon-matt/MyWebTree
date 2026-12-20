using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Simplified Chinese text for stored-tree messages.</summary>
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
        [MyWebTreeServicesStrings.TreeGone] = "那棵家谱已经不在了。",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "说明太长。",
        [MyWebTreeServicesStrings.DuplicateIds] = "两个人被给了同一个 id。",
        [MyWebTreeServicesStrings.GiveTreeAName] = "请给这棵树起个名字。",
        [MyWebTreeServicesStrings.NameTooLong] = "那个名字太长。",
    };
}