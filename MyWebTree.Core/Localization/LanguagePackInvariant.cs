using Localize;

namespace MyWebTree.Localization;

/// <summary>
/// English text shipped with MyWebTree. The culture is invariant, so it is the fallback
/// when a request culture has no translation.
/// </summary>
[LocalizePack]
public sealed class LanguagePackInvariant : ILanguagePack
{
    /// <summary>The invariant strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeCoreStrings.Kinship.Husband] = "Husband",
        [MyWebTreeCoreStrings.Kinship.Wife] = "Wife",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "Spouse",
        [MyWebTreeCoreStrings.Kinship.Father] = "Father",
        [MyWebTreeCoreStrings.Kinship.Mother] = "Mother",
        [MyWebTreeCoreStrings.Kinship.Parent] = "Parent",
        [MyWebTreeCoreStrings.Kinship.Son] = "Son",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "Daughter",
        [MyWebTreeCoreStrings.Kinship.Child] = "Child",
        [MyWebTreeCoreStrings.Kinship.Brother] = "Brother",
        [MyWebTreeCoreStrings.Kinship.Sister] = "Sister",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "Sibling",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "Grandfather",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "Grandmother",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "Grandparent",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "Grandson",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "Granddaughter",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "Grandchild",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "Uncle",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "Aunt",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "Aunt or uncle",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "Nephew",
        [MyWebTreeCoreStrings.Kinship.Niece] = "Niece",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "Nibling",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "Cousin",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "Son-in-law",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "Daughter-in-law",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "Child-in-law",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "Father-in-law",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "Mother-in-law",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "Parent-in-law",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "Brother-in-law",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "Sister-in-law",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "Sibling-in-law",

        [MyWebTreeCoreStrings.Rules.PersonGone] = "That person is no longer in the tree.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "Those two are already spouses.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "Choose which relative to add.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "A person can't be linked to themself.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "Choose which link to make.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "Those two are not linked.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "A set of parents needs one or two people.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} lists the same parent twice.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} already has birth parents.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} already has that set of parents.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "That set of parents is no longer there.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "Those two are already parent and child.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} already has two parents.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} already has two parents in that family.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} already has a father.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} already has a mother.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} can't be related to themself.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} has two sets of parents with the same id.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} has more than two parents.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} has the same set of parents more than once.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "{0}'s parents are dated before they were born.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "Parent and child links have to point both ways.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "A marriage has to be recorded for both people.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} can't be both married to and descended from the same person.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "That would make {0} their own ancestor.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "{0}'s death is dated before their birth.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "Those two are not linked in that set of parents.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} is a parent of {1} in more than one set. Choose which one to unlink.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} was born before {1}.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} died before {1} was born.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "The other parent is no longer in the tree.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "The other parent needs to be a spouse.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "Give this person a name.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "Names can be at most {0} characters.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "Death can't be dated before birth.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "Birth place is too long.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "Death place is too long.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "The picture address is too long.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "Notes are too long.",

        [MyWebTreeCoreStrings.Display.NoLongerExists] = "That no longer exists. It may have been deleted.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "You don't have permission to do that.",
        [MyWebTreeCoreStrings.Display.SignIn] = "Please sign in to continue.",
        [MyWebTreeCoreStrings.Display.Conflict] = "That conflicts with something that already exists.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "Some of the values supplied were not valid.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "The family tree is temporarily unavailable.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "Something went wrong. Please try again.",
    };
}
