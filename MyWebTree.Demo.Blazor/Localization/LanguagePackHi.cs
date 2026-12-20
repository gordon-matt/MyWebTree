using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Hindi text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackHi : ILanguagePack
{
    /// <summary>The Hindi strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "hi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Blazor डेमो",
        [MyWebTreeDemoStrings.Tree] = "वृक्ष",
        [MyWebTreeDemoStrings.FamilyTree] = "परिवार वृक्ष",
        [MyWebTreeDemoStrings.ClickACard] = "किसी कार्ड पर क्लिक करके व्यक्ति के बारे में पढ़ें और उसे पेड़ के केंद्र में रखें।",
        [MyWebTreeDemoStrings.Theme] = "थीम",
        [MyWebTreeDemoStrings.Auto] = "स्वतः",
        [MyWebTreeDemoStrings.Light] = "हल्की",
        [MyWebTreeDemoStrings.Dark] = "गहरी",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "पारिवारिक नाम बड़े अक्षरों में",
        [MyWebTreeDemoStrings.NewTree] = "नया वृक्ष",
        [MyWebTreeDemoStrings.ResetDemo] = "डेमो रीसेट करें",
        [MyWebTreeDemoStrings.ResetConfirm] = "यह हर वृक्ष हटाता है और Ward परिवार फिर से लोड करता है।",
        [MyWebTreeDemoStrings.Reset] = "रीसेट",
        [MyWebTreeDemoStrings.Cancel] = "रद्द करें",
        [MyWebTreeDemoStrings.Loading] = "परिवार लोड हो रहा है…",
        [MyWebTreeDemoStrings.Language] = "भाषा",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "कुछ गलत हो गया।",
        [MyWebTreeDemoStrings.Reload] = "फिर लोड करें",
        [MyWebTreeDemoStrings.CouldNotLoad] = "पृष्ठ लोड नहीं हो सका। उसे फिर लोड करें और फिर कोशिश करें।",
        [MyWebTreeDemoStrings.NotFound] = "नहीं मिला",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "वह पृष्ठ मौजूद नहीं है।",
    };
}