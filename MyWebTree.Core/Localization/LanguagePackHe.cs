using Localize;

namespace MyWebTree.Localization;

/// <summary>Hebrew text for kinship labels and family-rule messages.</summary>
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
        [MyWebTreeCoreStrings.Kinship.Husband] = "בעל",
        [MyWebTreeCoreStrings.Kinship.Wife] = "אישה",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "בן או בת זוג",
        [MyWebTreeCoreStrings.Kinship.Father] = "אב",
        [MyWebTreeCoreStrings.Kinship.Mother] = "אם",
        [MyWebTreeCoreStrings.Kinship.Parent] = "הורה",
        [MyWebTreeCoreStrings.Kinship.Son] = "בן",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "בת",
        [MyWebTreeCoreStrings.Kinship.Child] = "ילד",
        [MyWebTreeCoreStrings.Kinship.Brother] = "אח",
        [MyWebTreeCoreStrings.Kinship.Sister] = "אחות",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "אח או אחות",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "סבא",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "סבתא",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "סבא או סבתא",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "נכד",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "נכדה",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "נכד או נכדה",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "דוד",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "דודה",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "דודה או דוד",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "אחיין",
        [MyWebTreeCoreStrings.Kinship.Niece] = "אחיינית",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "אחיין או אחיינית",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "בן דוד",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "חתן",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "כלה",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "חתן או כלה",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "חם",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "חמות",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "הורה של בן הזוג",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "גיס",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "גיסה",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "גיס או גיסה",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "האדם הזה כבר לא בעץ.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "השניים כבר בני זוג.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "בחרו איזה קרוב להוסיף.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "אי אפשר לקשר אדם לעצמו.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "בחרו איזה קישור ליצור.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "השניים אינם מקושרים.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "ערכת הורים צריכה אדם אחד או שניים.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} מציין את אותו הורה פעמיים.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "ל{0} כבר יש הורי לידה.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "ל{0} כבר יש את ערכת ההורים הזו.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "ערכת ההורים הזו כבר לא קיימת.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "השניים כבר הורה וילד.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "ל{0} כבר יש שני הורים.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "ל{0} כבר יש שני הורים במשפחה הזו.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "ל{0} כבר יש אב.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "ל{0} כבר יש אם.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} לא יכול להיות קרוב של עצמו.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "ל{0} יש שתי ערכות הורים עם אותו id.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "ל{0} יש יותר משני הורים.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "ל{0} יש את אותה ערכת הורים יותר מפעם אחת.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "ההורים של {0} מתוארכים לפני הלידה.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "קישורי הורה וילד חייבים להצביע לשני הכיוונים.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "נישואין חייבים להירשם לשני האנשים.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} לא יכול להיות נשוי לאותו אדם וגם צאצא שלו.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "זה היה הופך את {0} לאב הקדמון של עצמו.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "המוות של {0} מתוארך לפני הלידה.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "השניים אינם מקושרים בערכת ההורים הזו.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} הוא הורה של {1} ביותר מערכה אחת. בחרו איזה קישור לנתק.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} נולד לפני {1}.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} מת לפני ש{1} נולד.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "ההורה האחר כבר לא בעץ.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "ההורה האחר צריך להיות בן זוג.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "תנו לאדם הזה שם.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "שמות יכולים להיות באורך של עד {0} תווים.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "אי אפשר לתארך מוות לפני לידה.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "מקום הלידה ארוך מדי.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "מקום המוות ארוך מדי.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "כתובת התמונה ארוכה מדי.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "ההערות ארוכות מדי.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "זה כבר לא קיים. ייתכן שנמחק.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "אין לכם הרשאה לעשות זאת.",
        [MyWebTreeCoreStrings.Display.SignIn] = "היכנסו כדי להמשיך.",
        [MyWebTreeCoreStrings.Display.Conflict] = "זה מתנגש עם משהו שכבר קיים.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "חלק מהערכים שסופקו לא היו תקינים.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "עץ המשפחה אינו זמין כרגע.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "משהו השתבש. נסו שוב.",
    };
}