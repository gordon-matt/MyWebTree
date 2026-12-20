using Localize;

namespace MyWebTree.Localization;

/// <summary>Arabic text for kinship labels and family-rule messages.</summary>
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
        [MyWebTreeCoreStrings.Kinship.Husband] = "زوج",
        [MyWebTreeCoreStrings.Kinship.Wife] = "زوجة",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "زوج أو زوجة",
        [MyWebTreeCoreStrings.Kinship.Father] = "أب",
        [MyWebTreeCoreStrings.Kinship.Mother] = "أم",
        [MyWebTreeCoreStrings.Kinship.Parent] = "والد",
        [MyWebTreeCoreStrings.Kinship.Son] = "ابن",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "ابنة",
        [MyWebTreeCoreStrings.Kinship.Child] = "طفل",
        [MyWebTreeCoreStrings.Kinship.Brother] = "أخ",
        [MyWebTreeCoreStrings.Kinship.Sister] = "أخت",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "أخ أو أخت",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "جد",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "جدة",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "جد أو جدة",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "حفيد",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "حفيدة",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "حفيد أو حفيدة",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "عم أو خال",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "عمة أو خالة",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "عمة أو خالة أو عم أو خال",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "ابن أخ أو ابن أخت",
        [MyWebTreeCoreStrings.Kinship.Niece] = "ابنة أخ أو ابنة أخت",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "ابن أو ابنة أخ أو أخت",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "ابن عم",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "صهر",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "كنة",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "صهر أو كنة",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "حما",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "حماة",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "والد الزوج",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "أخو الزوج",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "أخت الزوج",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "أخ أو أخت الزوج",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "هذا الشخص لم يعد في الشجرة.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "هذان الشخصان زوجان بالفعل.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "اختر القريب الذي تريد إضافته.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "لا يمكن ربط شخص بنفسه.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "اختر الرابط الذي تريد إنشاءه.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "هذان الشخصان غير مرتبطين.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "مجموعة الوالدين تحتاج شخصًا واحدًا أو شخصين.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} يذكر الوالد نفسه مرتين.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} لديه والدان بالولادة بالفعل.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} لديه مجموعة الوالدين هذه بالفعل.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "مجموعة الوالدين هذه لم تعد موجودة.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "هذان الشخصان والد وطفل بالفعل.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} لديه والدان بالفعل.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} لديه والدان بالفعل في تلك العائلة.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} لديه أب بالفعل.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} لديه أم بالفعل.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "لا يمكن أن يكون {0} قريبًا لنفسه.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} لديه مجموعتا والدين بنفس المعرّف id.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} لديه أكثر من والدين.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} لديه مجموعة الوالدين نفسها أكثر من مرة.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "والدا {0} مؤرخان قبل ولادته.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "روابط الوالد والطفل يجب أن تشير في الاتجاهين.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "يجب تسجيل الزواج لكلا الشخصين.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "لا يمكن أن يكون {0} متزوجًا من الشخص نفسه ومنحدرًا منه في الوقت ذاته.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "هذا سيجعل {0} سلفًا لنفسه.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "وفاة {0} مؤرخة قبل ولادته.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "هذان الشخصان غير مرتبطين في مجموعة الوالدين تلك.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} والد لـ {1} في أكثر من مجموعة. اختر أي رابط يُفك.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} وُلد قبل {1}.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} توفي قبل ولادة {1}.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "الوالد الآخر لم يعد في الشجرة.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "يجب أن يكون الوالد الآخر زوجًا.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "أعط هذا الشخص اسمًا.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "يمكن أن تكون الأسماء بطول {0} حرفًا على الأكثر.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "لا يمكن تأريخ الوفاة قبل الولادة.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "مكان الولادة طويل جدًا.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "مكان الوفاة طويل جدًا.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "عنوان الصورة طويل جدًا.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "الملاحظات طويلة جدًا.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "هذا لم يعد موجودًا. ربما حُذف.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "ليست لديك صلاحية للقيام بذلك.",
        [MyWebTreeCoreStrings.Display.SignIn] = "يرجى تسجيل الدخول للمتابعة.",
        [MyWebTreeCoreStrings.Display.Conflict] = "هذا يتعارض مع شيء موجود بالفعل.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "بعض القيم المدخلة لم تكن صالحة.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "شجرة العائلة غير متاحة مؤقتًا.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "حدث خطأ ما. يرجى المحاولة مرة أخرى.",
    };
}