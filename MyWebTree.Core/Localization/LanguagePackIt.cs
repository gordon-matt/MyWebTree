using Localize;

namespace MyWebTree.Localization;

/// <summary>Italian text for kinship labels and family-rule messages.</summary>
[LocalizePack]
public sealed class LanguagePackIt : ILanguagePack
{
    /// <summary>The Italian strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "it";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeCoreStrings.Kinship.Husband] = "Marito",
        [MyWebTreeCoreStrings.Kinship.Wife] = "Moglie",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "Coniuge",
        [MyWebTreeCoreStrings.Kinship.Father] = "Padre",
        [MyWebTreeCoreStrings.Kinship.Mother] = "Madre",
        [MyWebTreeCoreStrings.Kinship.Parent] = "Genitore",
        [MyWebTreeCoreStrings.Kinship.Son] = "Figlio",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "Figlia",
        [MyWebTreeCoreStrings.Kinship.Child] = "Figlio o figlia",
        [MyWebTreeCoreStrings.Kinship.Brother] = "Fratello",
        [MyWebTreeCoreStrings.Kinship.Sister] = "Sorella",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "Fratello o sorella",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "Nonno",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "Nonna",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "Nonno o nonna",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "Nipote",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "Nipote",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "Nipote",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "Zio",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "Zia",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "Zio o zia",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "Nipote",
        [MyWebTreeCoreStrings.Kinship.Niece] = "Nipote",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "Nipote",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "Cugino",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "Genero",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "Nuora",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "Genero o nuora",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "Suocero",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "Suocera",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "Suocero o suocera",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "Cognato",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "Cognata",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "Cognato o cognata",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "Quella persona non è più nell'albero.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "Quelle due persone sono già coniugi.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "Scegli quale parente aggiungere.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "Una persona non può essere collegata a se stessa.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "Scegli quale collegamento creare.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "Quelle due persone non sono collegate.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "Un gruppo di genitori richiede una o due persone.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} indica due volte lo stesso genitore.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} ha già i genitori di nascita.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} ha già quel gruppo di genitori.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "Quel gruppo di genitori non c'è più.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "Quelle due persone sono già genitore e figlio.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} ha già due genitori.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} ha già due genitori in quella famiglia.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} ha già un padre.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} ha già una madre.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} non può essere imparentato con se stesso.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} ha due gruppi di genitori con lo stesso id.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} ha più di due genitori.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} ha lo stesso gruppo di genitori più di una volta.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "I genitori di {0} sono datati prima della nascita.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "I collegamenti genitore-figlio devono andare in entrambe le direzioni.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "Un matrimonio deve essere registrato per entrambe le persone.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} non può essere sposato con una persona e discendere da lei allo stesso tempo.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "Così {0} diventerebbe antenato di se stesso.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "La morte di {0} è datata prima della nascita.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "Quelle due persone non sono collegate in quel gruppo di genitori.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} è genitore di {1} in più di un gruppo. Scegli quale scollegare.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} è nato prima di {1}.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} è morto prima che nascesse {1}.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "L'altro genitore non è più nell'albero.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "L'altro genitore deve essere un coniuge.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "Dai un nome a questa persona.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "I nomi possono avere al massimo {0} caratteri.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "La morte non può essere datata prima della nascita.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "Il luogo di nascita è troppo lungo.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "Il luogo di morte è troppo lungo.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "L'indirizzo dell'immagine è troppo lungo.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "Le note sono troppo lunghe.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "Non esiste più. Potrebbe essere stato eliminato.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "Non hai il permesso di farlo.",
        [MyWebTreeCoreStrings.Display.SignIn] = "Accedi per continuare.",
        [MyWebTreeCoreStrings.Display.Conflict] = "È in conflitto con qualcosa che esiste già.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "Alcuni dei valori forniti non erano validi.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "L'albero genealogico non è disponibile al momento.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "Qualcosa è andato storto. Riprova.",
    };
}