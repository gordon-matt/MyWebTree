using Localize;

namespace MyWebTree.Localization;

/// <summary>Japanese text for kinship labels and family-rule messages.</summary>
[LocalizePack]
public sealed class LanguagePackJa : ILanguagePack
{
    /// <summary>The Japanese strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ja";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeCoreStrings.Kinship.Husband] = "夫",
        [MyWebTreeCoreStrings.Kinship.Wife] = "妻",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "配偶者",
        [MyWebTreeCoreStrings.Kinship.Father] = "父",
        [MyWebTreeCoreStrings.Kinship.Mother] = "母",
        [MyWebTreeCoreStrings.Kinship.Parent] = "親",
        [MyWebTreeCoreStrings.Kinship.Son] = "息子",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "娘",
        [MyWebTreeCoreStrings.Kinship.Child] = "子",
        [MyWebTreeCoreStrings.Kinship.Brother] = "兄または弟",
        [MyWebTreeCoreStrings.Kinship.Sister] = "姉または妹",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "きょうだい",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "祖父",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "祖母",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "祖父母",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "孫息子",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "孫娘",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "孫",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "おじ",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "おば",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "おじまたはおば",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "おい",
        [MyWebTreeCoreStrings.Kinship.Niece] = "めい",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "おいまたはめい",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "いとこ",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "娘婿",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "嫁",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "義理の子",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "義父",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "義母",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "義理の親",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "義兄または義弟",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "義姉または義妹",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "義理のきょうだい",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "その人はもうツリーにいません。",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "その二人はすでに配偶者です。",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "追加する親族を選んでください。",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "自分自身とはつなげません。",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "作るつながりを選んでください。",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "その二人はつながっていません。",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "親の組には一人または二人が必要です。",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} は同じ親を二度書いています。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} にはすでに実の親がいます。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} にはすでにその親の組があります。",
        [MyWebTreeCoreStrings.Rules.SetGone] = "その親の組はもうありません。",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "その二人はすでに親と子です。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} にはすでに親が二人います。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} にはその家族ですでに親が二人います。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} にはすでに父がいます。",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} にはすでに母がいます。",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} は自分自身の親族にはなれません。",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} には同じ id の親の組が二つあります。",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} には親が三人以上います。",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} には同じ親の組が二度以上あります。",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "{0} の親の日付が誕生より前です。",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "親と子のつながりは両方の向きに必要です。",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "婚姻は両方の人について記録する必要があります。",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} は同じ人と結婚し、同時にその子孫ではいられません。",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "それだと {0} が自分自身の先祖になります。",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "{0} の死亡日が誕生より前です。",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "その二人はその親の組ではつながっていません。",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} は複数の組で {1} の親です。どちらを外すか選んでください。",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} は {1} より前に生まれています。",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} は {1} が生まれる前に亡くなっています。",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "もう一方の親はもうツリーにいません。",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "もう一方の親は配偶者である必要があります。",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "この人に名前を付けてください。",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "名前は最大 {0} 文字です。",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "死亡日を誕生より前にはできません。",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "出生地が長すぎます。",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "死亡地が長すぎます。",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "画像のアドレスが長すぎます。",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "メモが長すぎます。",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "それはもうありません。削除された可能性があります。",
        [MyWebTreeCoreStrings.Display.NoPermission] = "それを行う権限がありません。",
        [MyWebTreeCoreStrings.Display.SignIn] = "続けるにはサインインしてください。",
        [MyWebTreeCoreStrings.Display.Conflict] = "それはすでに存在するものと衝突します。",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "指定された値の一部が正しくありませんでした。",
        [MyWebTreeCoreStrings.Display.Unavailable] = "家系図は一時的に利用できません。",
        [MyWebTreeCoreStrings.Display.TryAgain] = "問題が起きました。もう一度試してください。",
    };
}