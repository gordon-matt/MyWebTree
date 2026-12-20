using Localize;

namespace MyWebTree.Localization;

/// <summary>Dutch text for kinship labels and family-rule messages.</summary>
[LocalizePack]
public sealed class LanguagePackNl : ILanguagePack
{
    /// <summary>The Dutch strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "nl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeCoreStrings.Kinship.Husband] = "Echtgenoot",
        [MyWebTreeCoreStrings.Kinship.Wife] = "Echtgenote",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "Partner",
        [MyWebTreeCoreStrings.Kinship.Father] = "Vader",
        [MyWebTreeCoreStrings.Kinship.Mother] = "Moeder",
        [MyWebTreeCoreStrings.Kinship.Parent] = "Ouder",
        [MyWebTreeCoreStrings.Kinship.Son] = "Zoon",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "Dochter",
        [MyWebTreeCoreStrings.Kinship.Child] = "Kind",
        [MyWebTreeCoreStrings.Kinship.Brother] = "Broer",
        [MyWebTreeCoreStrings.Kinship.Sister] = "Zus",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "Broer of zus",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "Grootvader",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "Grootmoeder",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "Grootouder",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "Kleinzoon",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "Kleindochter",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "Kleinkind",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "Oom",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "Tante",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "Tante of oom",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "Neef",
        [MyWebTreeCoreStrings.Kinship.Niece] = "Nicht",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "Neef of nicht",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "Neef of nicht",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "Schoonzoon",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "Schoondochter",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "Schoonkind",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "Schoonvader",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "Schoonmoeder",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "Schoonouder",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "Zwager",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "Schoonzus",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "Zwager of schoonzus",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "Die persoon staat niet meer in de boom.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "Die twee zijn al partners.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "Kies welk familielid u wilt toevoegen.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "Een persoon kan niet aan zichzelf worden gekoppeld.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "Kies welke koppeling u wilt maken.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "Die twee zijn niet gekoppeld.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "Een oudergroep heeft één of twee personen nodig.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} noemt dezelfde ouder twee keer.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} heeft al geboorteouders.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} heeft die oudergroep al.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "Die oudergroep is er niet meer.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "Die twee zijn al ouder en kind.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} heeft al twee ouders.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} heeft in dat gezin al twee ouders.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} heeft al een vader.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} heeft al een moeder.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} kan niet aan zichzelf verwant zijn.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} heeft twee oudergroepen met dezelfde id.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} heeft meer dan twee ouders.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} heeft dezelfde oudergroep meer dan eens.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "De ouders van {0} zijn gedateerd vóór de geboorte.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "Ouder-kindkoppelingen moeten beide kanten op wijzen.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "Een huwelijk moet voor beide personen zijn vastgelegd.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} kan niet tegelijk met dezelfde persoon getrouwd zijn en van die persoon afstammen.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "Dan zou {0} de eigen voorouder zijn.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "Het overlijden van {0} is gedateerd vóór de geboorte.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "Die twee zijn in die oudergroep niet gekoppeld.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} is in meer dan één groep ouder van {1}. Kies welke u wilt ontkoppelen.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} is geboren vóór {1}.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} overleed voordat {1} werd geboren.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "De andere ouder staat niet meer in de boom.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "De andere ouder moet een partner zijn.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "Geef deze persoon een naam.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "Namen mogen hoogstens {0} tekens lang zijn.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "Overlijden kan niet vóór de geboorte worden gedateerd.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "De geboorteplaats is te lang.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "De plaats van overlijden is te lang.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "Het afbeeldingsadres is te lang.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "De notities zijn te lang.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "Dat bestaat niet meer. Het is misschien verwijderd.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "U hebt geen toestemming om dat te doen.",
        [MyWebTreeCoreStrings.Display.SignIn] = "Meld u aan om door te gaan.",
        [MyWebTreeCoreStrings.Display.Conflict] = "Dat botst met iets dat al bestaat.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "Sommige opgegeven waarden waren ongeldig.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "De stamboom is tijdelijk niet beschikbaar.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "Er ging iets mis. Probeer het opnieuw.",
    };
}