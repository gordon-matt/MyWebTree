using Localize;

namespace MyWebTree.Localization;

/// <summary>Swedish text for kinship labels and family-rule messages.</summary>
[LocalizePack]
public sealed class LanguagePackSv : ILanguagePack
{
    /// <summary>The Swedish strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "sv";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeCoreStrings.Kinship.Husband] = "Make",
        [MyWebTreeCoreStrings.Kinship.Wife] = "Maka",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "Make eller maka",
        [MyWebTreeCoreStrings.Kinship.Father] = "Far",
        [MyWebTreeCoreStrings.Kinship.Mother] = "Mor",
        [MyWebTreeCoreStrings.Kinship.Parent] = "Förälder",
        [MyWebTreeCoreStrings.Kinship.Son] = "Son",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "Dotter",
        [MyWebTreeCoreStrings.Kinship.Child] = "Barn",
        [MyWebTreeCoreStrings.Kinship.Brother] = "Bror",
        [MyWebTreeCoreStrings.Kinship.Sister] = "Syster",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "Syskon",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "Farfar eller morfar",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "Farmor eller mormor",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "Mor- eller farförälder",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "Sonson eller dotterson",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "Sondotter eller dotterdotter",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "Barnbarn",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "Farbror eller morbror",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "Faster eller moster",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "Faster, moster, farbror eller morbror",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "Brorson eller systerson",
        [MyWebTreeCoreStrings.Kinship.Niece] = "Brorsdotter eller systerdotter",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "Syskonbarn",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "Kusin",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "Svärson",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "Svärdotter",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "Svärbarn",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "Svärfar",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "Svärmor",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "Svärförälder",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "Svåger",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "Svägerska",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "Svåger eller svägerska",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "Den personen finns inte längre i trädet.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "De två är redan makar.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "Välj vilken släkting som ska läggas till.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "En person kan inte länkas till sig själv.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "Välj vilken länk som ska skapas.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "De två är inte länkade.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "En föräldragrupp behöver en eller två personer.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} anger samma förälder två gånger.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} har redan biologiska föräldrar.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} har redan den föräldragruppen.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "Den föräldragruppen finns inte längre.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "De två är redan förälder och barn.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} har redan två föräldrar.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} har redan två föräldrar i den familjen.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} har redan en far.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} har redan en mor.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} kan inte vara släkt med sig själv.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} har två föräldragrupper med samma id.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} har fler än två föräldrar.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} har samma föräldragrupp mer än en gång.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "Föräldrarna till {0} är daterade före födelsen.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "Förälder-barn-länkar måste peka åt båda hållen.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "Ett äktenskap måste registreras för båda personerna.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} kan inte både vara gift med samma person och härstamma från hen.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "Det skulle göra {0} till sin egen förfader.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "Dödsfallet för {0} är daterat före födelsen.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "De två är inte länkade i den föräldragruppen.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} är förälder till {1} i mer än en grupp. Välj vilken som ska kopplas bort.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} föddes före {1}.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} dog innan {1} föddes.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "Den andra föräldern finns inte längre i trädet.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "Den andra föräldern måste vara en make eller maka.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "Ge den här personen ett namn.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "Namn får vara högst {0} tecken.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "Dödsfall kan inte dateras före födelsen.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "Födelseorten är för lång.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "Dödsorten är för lång.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "Bildadressen är för lång.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "Anteckningarna är för långa.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "Det finns inte längre. Det kan ha tagits bort.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "Du har inte behörighet att göra det.",
        [MyWebTreeCoreStrings.Display.SignIn] = "Logga in för att fortsätta.",
        [MyWebTreeCoreStrings.Display.Conflict] = "Det krockar med något som redan finns.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "Några av de angivna värdena var ogiltiga.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "Släktträdet är tillfälligt otillgängligt.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "Något gick fel. Försök igen.",
    };
}