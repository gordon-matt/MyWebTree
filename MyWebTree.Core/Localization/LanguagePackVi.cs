using Localize;

namespace MyWebTree.Localization;

/// <summary>Vietnamese text for kinship labels and family-rule messages.</summary>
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
        [MyWebTreeCoreStrings.Kinship.Husband] = "Chồng",
        [MyWebTreeCoreStrings.Kinship.Wife] = "Vợ",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "Vợ hoặc chồng",
        [MyWebTreeCoreStrings.Kinship.Father] = "Cha",
        [MyWebTreeCoreStrings.Kinship.Mother] = "Mẹ",
        [MyWebTreeCoreStrings.Kinship.Parent] = "Cha mẹ",
        [MyWebTreeCoreStrings.Kinship.Son] = "Con trai",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "Con gái",
        [MyWebTreeCoreStrings.Kinship.Child] = "Con",
        [MyWebTreeCoreStrings.Kinship.Brother] = "Anh hoặc em trai",
        [MyWebTreeCoreStrings.Kinship.Sister] = "Chị hoặc em gái",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "Anh chị em",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "Ông",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "Bà",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "Ông hoặc bà",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "Cháu trai",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "Cháu gái",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "Cháu",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "Chú, bác hoặc cậu",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "Cô, dì hoặc thím",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "Cô, dì, chú, bác hoặc cậu",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "Cháu trai",
        [MyWebTreeCoreStrings.Kinship.Niece] = "Cháu gái",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "Cháu",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "Anh chị em họ",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "Con rể",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "Con dâu",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "Con rể hoặc con dâu",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "Bố chồng hoặc bố vợ",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "Mẹ chồng hoặc mẹ vợ",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "Cha mẹ vợ hoặc chồng",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "Anh em chồng hoặc vợ",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "Chị em chồng hoặc vợ",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "Anh chị em vợ hoặc chồng",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "Người đó không còn trong cây.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "Hai người đó đã là vợ chồng.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "Chọn người thân cần thêm.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "Không thể nối một người với chính họ.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "Chọn liên kết cần tạo.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "Hai người đó chưa được nối.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "Một bộ cha mẹ cần một hoặc hai người.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} ghi cùng một cha mẹ hai lần.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} đã có cha mẹ ruột.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} đã có bộ cha mẹ đó.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "Bộ cha mẹ đó không còn nữa.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "Hai người đó đã là cha mẹ và con.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} đã có hai cha mẹ.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} đã có hai cha mẹ trong gia đình đó.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} đã có cha.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} đã có mẹ.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} không thể là họ hàng của chính mình.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} có hai bộ cha mẹ cùng một id.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} có hơn hai cha mẹ.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} có cùng một bộ cha mẹ hơn một lần.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "Cha mẹ của {0} được ghi ngày trước khi họ sinh.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "Liên kết cha mẹ và con phải đi cả hai chiều.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "Hôn nhân phải được ghi cho cả hai người.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} không thể vừa kết hôn với một người vừa là hậu duệ của người đó.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "Điều đó sẽ khiến {0} thành tổ tiên của chính mình.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "Ngày mất của {0} trước ngày sinh.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "Hai người đó không được nối trong bộ cha mẹ đó.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} là cha mẹ của {1} trong hơn một bộ. Chọn liên kết cần gỡ.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} sinh trước {1}.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} mất trước khi {1} sinh.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "Cha mẹ kia không còn trong cây.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "Cha mẹ kia cần là vợ hoặc chồng.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "Hãy đặt tên cho người này.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "Tên dài tối đa {0} ký tự.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "Ngày mất không được trước ngày sinh.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "Nơi sinh quá dài.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "Nơi mất quá dài.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "Địa chỉ ảnh quá dài.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "Ghi chú quá dài.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "Thứ đó không còn. Có thể đã bị xóa.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "Bạn không có quyền làm việc đó.",
        [MyWebTreeCoreStrings.Display.SignIn] = "Hãy đăng nhập để tiếp tục.",
        [MyWebTreeCoreStrings.Display.Conflict] = "Điều đó xung đột với thứ đã có.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "Một số giá trị đã nhập không hợp lệ.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "Cây gia đình tạm thời không dùng được.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "Đã xảy ra lỗi. Hãy thử lại.",
    };
}