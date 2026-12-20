using Localize;

namespace MyWebTree.Localization;

/// <summary>Turkish text for kinship labels and family-rule messages.</summary>
[LocalizePack]
public sealed class LanguagePackTr : ILanguagePack
{
    /// <summary>The Turkish strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "tr";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeCoreStrings.Kinship.Husband] = "Koca",
        [MyWebTreeCoreStrings.Kinship.Wife] = "Karı",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "Eş",
        [MyWebTreeCoreStrings.Kinship.Father] = "Baba",
        [MyWebTreeCoreStrings.Kinship.Mother] = "Anne",
        [MyWebTreeCoreStrings.Kinship.Parent] = "Ebeveyn",
        [MyWebTreeCoreStrings.Kinship.Son] = "Oğul",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "Kız",
        [MyWebTreeCoreStrings.Kinship.Child] = "Çocuk",
        [MyWebTreeCoreStrings.Kinship.Brother] = "Erkek kardeş",
        [MyWebTreeCoreStrings.Kinship.Sister] = "Kız kardeş",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "Kardeş",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "Büyükbaba",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "Büyükanne",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "Büyükanne veya büyükbaba",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "Erkek torun",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "Kız torun",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "Torun",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "Amca veya dayı",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "Hala veya teyze",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "Hala, teyze, amca veya dayı",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "Erkek yeğen",
        [MyWebTreeCoreStrings.Kinship.Niece] = "Kız yeğen",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "Yeğen",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "Kuzen",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "Damat",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "Gelin",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "Damat veya gelin",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "Kayınpeder",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "Kayınvalide",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "Kayın ebeveyn",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "Kayınbirader",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "Görümce veya baldız",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "Kayın kardeş",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "Bu kişi artık ağaçta değil.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "Bu ikisi zaten eş.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "Hangi akrabayı ekleyeceğinizi seçin.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "Bir kişi kendisine bağlanamaz.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "Hangi bağın kurulacağını seçin.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "Bu ikisi bağlı değil.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "Bir ebeveyn kümesi bir veya iki kişi ister.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} aynı ebeveyni iki kez listeliyor.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} zaten doğum ebeveynlerine sahip.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} zaten bu ebeveyn kümesine sahip.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "Bu ebeveyn kümesi artık yok.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "Bu ikisi zaten ebeveyn ve çocuk.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} zaten iki ebeveyne sahip.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} o ailede zaten iki ebeveyne sahip.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} zaten bir babaya sahip.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} zaten bir anneye sahip.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} kendisiyle akraba olamaz.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} aynı id değerine sahip iki ebeveyn kümesine sahip.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} ikiden fazla ebeveyne sahip.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} aynı ebeveyn kümesine birden fazla kez sahip.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "{0} kişisinin ebeveynleri doğumdan önce tarihlenmiş.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "Ebeveyn ve çocuk bağları iki yönü de göstermelidir.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "Bir evlilik her iki kişi için de kaydedilmelidir.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} aynı kişiyle hem evli olup hem de ondan gelemez.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "Bu, {0} kişisini kendi atası yapardı.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "{0} kişisinin ölümü doğumdan önce tarihlenmiş.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "Bu ikisi o ebeveyn kümesinde bağlı değil.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0}, {1} kişisinin birden fazla kümede ebeveyni. Hangisinin çözüleceğini seçin.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0}, {1} kişisinden önce doğdu.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0}, {1} doğmadan önce öldü.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "Diğer ebeveyn artık ağaçta değil.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "Diğer ebeveynin eş olması gerekir.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "Bu kişiye bir ad verin.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "Adlar en fazla {0} karakter olabilir.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "Ölüm, doğumdan önce tarihlenemez.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "Doğum yeri çok uzun.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "Ölüm yeri çok uzun.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "Resim adresi çok uzun.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "Notlar çok uzun.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "Bu artık yok. Silinmiş olabilir.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "Bunu yapma izniniz yok.",
        [MyWebTreeCoreStrings.Display.SignIn] = "Devam etmek için oturum açın.",
        [MyWebTreeCoreStrings.Display.Conflict] = "Bu, zaten var olan bir şeyle çakışıyor.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "Verilen değerlerden bazıları geçerli değildi.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "Aile ağacı geçici olarak kullanılamıyor.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "Bir şeyler ters gitti. Lütfen yeniden deneyin.",
    };
}