using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Arabic text for the demo host.</summary>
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
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "عرض Blazor",
        [MyWebTreeDemoStrings.Tree] = "الشجرة",
        [MyWebTreeDemoStrings.FamilyTree] = "شجرة العائلة",
        [MyWebTreeDemoStrings.ClickACard] = "انقر بطاقة لقراءة المزيد عن الشخص ووضعه في وسط الشجرة.",
        [MyWebTreeDemoStrings.Theme] = "السمة",
        [MyWebTreeDemoStrings.Auto] = "تلقائي",
        [MyWebTreeDemoStrings.Light] = "فاتح",
        [MyWebTreeDemoStrings.Dark] = "داكن",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "كتابة أسماء العائلة بأحرف كبيرة",
        [MyWebTreeDemoStrings.NewTree] = "شجرة جديدة",
        [MyWebTreeDemoStrings.ResetDemo] = "إعادة ضبط العرض",
        [MyWebTreeDemoStrings.ResetConfirm] = "هذا يحذف كل شجرة ويعيد تحميل عائلة Ward.",
        [MyWebTreeDemoStrings.Reset] = "إعادة ضبط",
        [MyWebTreeDemoStrings.Cancel] = "إلغاء",
        [MyWebTreeDemoStrings.Loading] = "جارٍ تحميل العائلة…",
        [MyWebTreeDemoStrings.Language] = "اللغة",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "حدث خطأ ما.",
        [MyWebTreeDemoStrings.Reload] = "إعادة التحميل",
        [MyWebTreeDemoStrings.CouldNotLoad] = "تعذر تحميل الصفحة. أعد تحميلها وحاول مرة أخرى.",
        [MyWebTreeDemoStrings.NotFound] = "غير موجود",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "هذه الصفحة غير موجودة.",
    };
}