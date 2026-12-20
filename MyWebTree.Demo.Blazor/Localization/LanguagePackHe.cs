using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Hebrew text for the demo host.</summary>
[LocalizePack]
public sealed class LanguagePackHe : ILanguagePack
{
    /// <summary>The Hebrew strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "he";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "הדגמת Blazor",
        [MyWebTreeDemoStrings.Tree] = "עץ",
        [MyWebTreeDemoStrings.FamilyTree] = "עץ משפחה",
        [MyWebTreeDemoStrings.ClickACard] = "לחצו על כרטיס כדי לקרוא על האדם ולשים אותו במרכז העץ.",
        [MyWebTreeDemoStrings.Theme] = "ערכת נושא",
        [MyWebTreeDemoStrings.Auto] = "אוטומטי",
        [MyWebTreeDemoStrings.Light] = "בהיר",
        [MyWebTreeDemoStrings.Dark] = "כהה",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "שמות משפחה באותיות גדולות",
        [MyWebTreeDemoStrings.NewTree] = "עץ חדש",
        [MyWebTreeDemoStrings.ResetDemo] = "איפוס ההדגמה",
        [MyWebTreeDemoStrings.ResetConfirm] = "זה מוחק כל עץ וטוען מחדש את משפחת Ward.",
        [MyWebTreeDemoStrings.Reset] = "איפוס",
        [MyWebTreeDemoStrings.Cancel] = "ביטול",
        [MyWebTreeDemoStrings.Loading] = "טוען את המשפחה…",
        [MyWebTreeDemoStrings.Language] = "שפה",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "משהו השתבש.",
        [MyWebTreeDemoStrings.Reload] = "טעינה מחדש",
        [MyWebTreeDemoStrings.CouldNotLoad] = "לא ניתן לטעון את הדף. טענו אותו מחדש ונסו שוב.",
        [MyWebTreeDemoStrings.NotFound] = "לא נמצא",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "הדף הזה לא קיים.",
    };
}