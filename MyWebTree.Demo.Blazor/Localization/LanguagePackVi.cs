using Localize;

namespace MyWebTree.Demo.Blazor.Localization;

/// <summary>Vietnamese text for the demo host.</summary>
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
        [MyWebTreeDemoStrings.Title] = "MyWebTree",
        [MyWebTreeDemoStrings.BlazorDemo] = "Bản demo Blazor",
        [MyWebTreeDemoStrings.Tree] = "Cây",
        [MyWebTreeDemoStrings.FamilyTree] = "Cây gia đình",
        [MyWebTreeDemoStrings.ClickACard] = "Bấm một thẻ để đọc về người đó và đặt họ vào giữa cây.",
        [MyWebTreeDemoStrings.Theme] = "Giao diện",
        [MyWebTreeDemoStrings.Auto] = "Tự động",
        [MyWebTreeDemoStrings.Light] = "Sáng",
        [MyWebTreeDemoStrings.Dark] = "Tối",
        [MyWebTreeDemoStrings.CapitalizeFamilyNames] = "Viết họ bằng chữ hoa",
        [MyWebTreeDemoStrings.NewTree] = "Cây mới",
        [MyWebTreeDemoStrings.ResetDemo] = "Đặt lại bản demo",
        [MyWebTreeDemoStrings.ResetConfirm] = "Việc này xóa mọi cây và tải lại gia đình Ward.",
        [MyWebTreeDemoStrings.Reset] = "Đặt lại",
        [MyWebTreeDemoStrings.Cancel] = "Hủy",
        [MyWebTreeDemoStrings.Loading] = "Đang tải gia đình…",
        [MyWebTreeDemoStrings.Language] = "Ngôn ngữ",
        [MyWebTreeDemoStrings.SomethingWentWrong] = "Đã xảy ra lỗi.",
        [MyWebTreeDemoStrings.Reload] = "Tải lại",
        [MyWebTreeDemoStrings.CouldNotLoad] = "Không tải được trang. Hãy tải lại và thử lại.",
        [MyWebTreeDemoStrings.NotFound] = "Không tìm thấy",
        [MyWebTreeDemoStrings.PageDoesNotExist] = "Trang đó không tồn tại.",
    };
}