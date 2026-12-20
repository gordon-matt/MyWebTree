using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Korean text for stored-tree messages.</summary>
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
        [MyWebTreeServicesStrings.TreeGone] = "그 가족 나무는 더 이상 없습니다.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "설명이 너무 깁니다.",
        [MyWebTreeServicesStrings.DuplicateIds] = "두 사람에게 같은 id가 주어졌습니다.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "나무에 이름을 지어 주세요.",
        [MyWebTreeServicesStrings.NameTooLong] = "그 이름은 너무 깁니다.",
    };
}