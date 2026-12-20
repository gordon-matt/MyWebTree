using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Vietnamese text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackVi : ILanguagePack
{
    /// <summary>The Vietnamese strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "vi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "Cây gia đình đó không còn.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "Mô tả quá dài.",
        [MyWebTreeServicesStrings.DuplicateIds] = "Hai người được gán cùng một id.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Hãy đặt tên cho cây.",
        [MyWebTreeServicesStrings.NameTooLong] = "Tên đó quá dài.",
    };
}