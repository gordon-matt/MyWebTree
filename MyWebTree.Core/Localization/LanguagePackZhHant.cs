using Localize;

namespace MyWebTree.Localization;

/// <summary>Traditional Chinese text for kinship labels and family-rule messages.</summary>
[LocalizePack]
public sealed class LanguagePackZhHant : ILanguagePack
{
    /// <summary>The Traditional Chinese strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "zh-Hant";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeCoreStrings.Kinship.Husband] = "丈夫",
        [MyWebTreeCoreStrings.Kinship.Wife] = "妻子",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "配偶",
        [MyWebTreeCoreStrings.Kinship.Father] = "父親",
        [MyWebTreeCoreStrings.Kinship.Mother] = "母親",
        [MyWebTreeCoreStrings.Kinship.Parent] = "父母",
        [MyWebTreeCoreStrings.Kinship.Son] = "兒子",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "女兒",
        [MyWebTreeCoreStrings.Kinship.Child] = "子女",
        [MyWebTreeCoreStrings.Kinship.Brother] = "兄弟",
        [MyWebTreeCoreStrings.Kinship.Sister] = "姐妹",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "兄弟姐妹",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "祖父",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "祖母",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "祖父母",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "孫子",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "孫女",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "孫輩",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "叔伯或舅舅",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "姑母或姨母",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "叔伯、舅舅、姑母或姨母",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "侄子或外甥",
        [MyWebTreeCoreStrings.Kinship.Niece] = "侄女或外甥女",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "侄甥",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "堂表親",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "女婿",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "兒媳",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "女婿或兒媳",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "公公或岳父",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "婆婆或岳母",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "配偶的父母",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "夫兄或妻兄",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "夫姐或妻姐",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "配偶的兄弟姐妹",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "這個人已經不在樹裡。",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "這兩人已經是配偶。",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "選擇要添加的親屬。",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "不能把一個人連到自己。",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "選擇要建立的連接。",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "這兩人沒有連接。",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "一組父母需要一人或兩人。",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} 把同一位父母寫了兩次。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} 已經有親生父母。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} 已經有這一組父母。",
        [MyWebTreeCoreStrings.Rules.SetGone] = "這一組父母已經不在了。",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "這兩人已經是父母和子女。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} 已經有兩位父母。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} 在那個家庭裡已經有兩位父母。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} 已經有父親。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} 已經有母親。",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} 不能和自己成為親屬。",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} 有兩組父母使用同一個 id。",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} 的父母超過兩位。",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} 有同一組父母出現了不止一次。",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "{0} 的父母日期早于出生。",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "父母和子女的連接必須雙向。",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "婚姻必須為雙方都記下。",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} 不能既與同一人結婚，又是其後代。",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "那樣會讓 {0} 成為自己的祖先。",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "{0} 的死亡日期早于出生。",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "這兩人在那一組父母裡沒有連接。",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} 在不止一組裡是 {1} 的父母。請選擇要解除哪一條。",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} 出生早于 {1}。",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} 在 {1} 出生前已經去世。",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "另一位父母已經不在樹裡。",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "另一位父母需要是配偶。",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "請給這個人起個名字。",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "名字最多 {0} 個字符。",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "死亡日期不能早于出生。",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "出生地太長。",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "死亡地太長。",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "圖片地址太長。",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "備註太長。",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "它已經不在了。可能已被刪除。",
        [MyWebTreeCoreStrings.Display.NoPermission] = "你沒有權限這樣做。",
        [MyWebTreeCoreStrings.Display.SignIn] = "請登錄後繼續。",
        [MyWebTreeCoreStrings.Display.Conflict] = "這與已經存在的内容衝突。",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "提供的部分值無效。",
        [MyWebTreeCoreStrings.Display.Unavailable] = "家譜暫時不可用。",
        [MyWebTreeCoreStrings.Display.TryAgain] = "出了點問題。請再試一次。",
    };
}