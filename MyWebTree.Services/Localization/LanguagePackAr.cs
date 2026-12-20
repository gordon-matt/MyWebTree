using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Arabic text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackAr : ILanguagePack
{
    /// <summary>The Arabic strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ar";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "شجرة العائلة هذه لم تعد موجودة.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "الوصف طويل جدًا.",
        [MyWebTreeServicesStrings.DuplicateIds] = "أُعطي شخصان المعرّف id نفسه.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "أعط الشجرة اسمًا.",
        [MyWebTreeServicesStrings.NameTooLong] = "هذا الاسم طويل جدًا.",
    };
}