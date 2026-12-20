using Localize;

namespace MyWebTree.Localization;

/// <summary>Simplified Chinese text for kinship labels and family-rule messages.</summary>
[LocalizePack]
public sealed class LanguagePackZhHans : ILanguagePack
{
    /// <summary>The Simplified Chinese strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "zh-Hans";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeCoreStrings.Kinship.Husband] = "丈夫",
        [MyWebTreeCoreStrings.Kinship.Wife] = "妻子",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "配偶",
        [MyWebTreeCoreStrings.Kinship.Father] = "父亲",
        [MyWebTreeCoreStrings.Kinship.Mother] = "母亲",
        [MyWebTreeCoreStrings.Kinship.Parent] = "父母",
        [MyWebTreeCoreStrings.Kinship.Son] = "儿子",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "女儿",
        [MyWebTreeCoreStrings.Kinship.Child] = "子女",
        [MyWebTreeCoreStrings.Kinship.Brother] = "兄弟",
        [MyWebTreeCoreStrings.Kinship.Sister] = "姐妹",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "兄弟姐妹",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "祖父",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "祖母",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "祖父母",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "孙子",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "孙女",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "孙辈",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "叔伯或舅舅",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "姑母或姨母",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "叔伯、舅舅、姑母或姨母",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "侄子或外甥",
        [MyWebTreeCoreStrings.Kinship.Niece] = "侄女或外甥女",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "侄甥",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "堂表亲",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "女婿",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "儿媳",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "女婿或儿媳",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "公公或岳父",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "婆婆或岳母",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "配偶的父母",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "夫兄或妻兄",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "夫姐或妻姐",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "配偶的兄弟姐妹",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "这个人已经不在树里。",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "这两人已经是配偶。",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "选择要添加的亲属。",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "不能把一个人连到自己。",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "选择要建立的连接。",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "这两人没有连接。",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "一组父母需要一人或两人。",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} 把同一位父母写了两次。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} 已经有亲生父母。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} 已经有这一组父母。",
        [MyWebTreeCoreStrings.Rules.SetGone] = "这一组父母已经不在了。",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "这两人已经是父母和子女。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} 已经有两位父母。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} 在那个家庭里已经有两位父母。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} 已经有父亲。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} 已经有母亲。",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} 不能和自己成为亲属。",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} 有两组父母使用同一个 id。",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} 的父母超过两位。",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} 有同一组父母出现了不止一次。",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "{0} 的父母日期早于出生。",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "父母和子女的连接必须双向。",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "婚姻必须为双方都记下。",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} 不能既与同一人结婚，又是其后代。",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "那样会让 {0} 成为自己的祖先。",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "{0} 的死亡日期早于出生。",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "这两人在那一组父母里没有连接。",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} 在不止一组里是 {1} 的父母。请选择要解除哪一条。",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} 出生早于 {1}。",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} 在 {1} 出生前已经去世。",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "另一位父母已经不在树里。",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "另一位父母需要是配偶。",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "请给这个人起个名字。",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "名字最多 {0} 个字符。",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "死亡日期不能早于出生。",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "出生地太长。",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "死亡地太长。",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "图片地址太长。",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "备注太长。",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "它已经不在了。可能已被删除。",
        [MyWebTreeCoreStrings.Display.NoPermission] = "你没有权限这样做。",
        [MyWebTreeCoreStrings.Display.SignIn] = "请登录后继续。",
        [MyWebTreeCoreStrings.Display.Conflict] = "这与已经存在的内容冲突。",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "提供的部分值无效。",
        [MyWebTreeCoreStrings.Display.Unavailable] = "家谱暂时不可用。",
        [MyWebTreeCoreStrings.Display.TryAgain] = "出了点问题。请再试一次。",
    };
}