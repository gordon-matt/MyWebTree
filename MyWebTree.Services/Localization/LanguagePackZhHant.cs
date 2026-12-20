using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Traditional Chinese text for stored-tree messages.</summary>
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
        [MyWebTreeServicesStrings.TreeGone] = "那棵家譜已經不在了。",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "說明太長。",
        [MyWebTreeServicesStrings.DuplicateIds] = "兩個人被給了同一個 id。",
        [MyWebTreeServicesStrings.GiveTreeAName] = "請給這棵樹起個名字。",
        [MyWebTreeServicesStrings.NameTooLong] = "那個名字太長。",
    };
}