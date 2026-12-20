using Localize;

namespace MyWebTree.Localization;

/// <summary>French (Canada) text for kinship labels and family-rule messages.</summary>
[LocalizePack]
public sealed class LanguagePackFrCA : ILanguagePack
{
    /// <summary>The French (Canada) strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "fr-CA";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeCoreStrings.Kinship.Husband] = "Mari",
        [MyWebTreeCoreStrings.Kinship.Wife] = "Femme",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "Conjoint",
        [MyWebTreeCoreStrings.Kinship.Father] = "Père",
        [MyWebTreeCoreStrings.Kinship.Mother] = "Mère",
        [MyWebTreeCoreStrings.Kinship.Parent] = "Parent",
        [MyWebTreeCoreStrings.Kinship.Son] = "Fils",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "Fille",
        [MyWebTreeCoreStrings.Kinship.Child] = "Enfant",
        [MyWebTreeCoreStrings.Kinship.Brother] = "Frère",
        [MyWebTreeCoreStrings.Kinship.Sister] = "Sœur",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "Frère ou sœur",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "Grand-père",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "Grand-mère",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "Grand-parent",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "Petit-fils",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "Petite-fille",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "Petit-enfant",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "Oncle",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "Tante",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "Tante ou oncle",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "Neveu",
        [MyWebTreeCoreStrings.Kinship.Niece] = "Nièce",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "Neveu ou nièce",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "Cousin",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "Gendre",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "Belle-fille",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "Enfant par alliance",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "Beau-père",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "Belle-mère",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "Beau-parent",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "Beau-frère",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "Belle-sœur",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "Beau-frère ou belle-sœur",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "Cette personne n'est plus dans l'arbre.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "Ces deux personnes sont déjà conjoints.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "Choisissez le parent à ajouter.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "Une personne ne peut pas être liée à elle-même.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "Choisissez le lien à créer.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "Ces deux personnes ne sont pas liées.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "Un ensemble de parents a besoin d'une ou deux personnes.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} indique deux fois le même parent.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} a déjà des parents de naissance.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} a déjà cet ensemble de parents.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "Cet ensemble de parents n'est plus là.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "Ces deux personnes sont déjà parent et enfant.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} a déjà deux parents.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} a déjà deux parents dans cette famille.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} a déjà un père.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} a déjà une mère.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} ne peut pas être lié à lui-même.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} a deux ensembles de parents avec le même id.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} a plus de deux parents.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} a le même ensemble de parents plus d'une fois.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "Les parents de {0} sont datés avant sa naissance.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "Les liens parent-enfant doivent aller dans les deux sens.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "Un mariage doit être enregistré pour les deux personnes.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} ne peut pas être à la fois marié à une personne et descendre d'elle.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "Cela ferait de {0} son propre ancêtre.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "Le décès de {0} est daté avant sa naissance.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "Ces deux personnes ne sont pas liées dans cet ensemble de parents.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} est parent de {1} dans plus d'un ensemble. Choisissez lequel détacher.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} est né avant {1}.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} est décédé avant la naissance de {1}.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "L'autre parent n'est plus dans l'arbre.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "L'autre parent doit être un conjoint.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "Donnez un nom à cette personne.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "Les noms peuvent compter au plus {0} caractères.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "Le décès ne peut pas être daté avant la naissance.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "Le lieu de naissance est trop long.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "Le lieu de décès est trop long.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "L'adresse de l'image est trop longue.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "Les notes sont trop longues.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "Cela n'existe plus. Cela a peut-être été supprimé.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "Vous n'avez pas l'autorisation de faire cela.",
        [MyWebTreeCoreStrings.Display.SignIn] = "Veuillez vous connecter pour continuer.",
        [MyWebTreeCoreStrings.Display.Conflict] = "Cela entre en conflit avec quelque chose qui existe déjà.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "Certaines des valeurs fournies n'étaient pas valides.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "L'arbre généalogique est temporairement indisponible.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "Un problème est survenu. Veuillez essayer de nouveau.",
    };
}