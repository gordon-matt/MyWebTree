namespace MyWebTree.Localization;

/// <summary>
/// Catalog keys for kinship labels and family-rule messages. Each value is a key, not the English text.
/// The invariant text lives in <see cref="LanguagePackInvariant"/>.
/// </summary>
public static class MyWebTreeCoreStrings
{
    /// <summary>Key prefix. The value is <c>MyWebTree.Core/</c>.</summary>
    public const string Prefix = "MyWebTree.Core/";

    /// <summary>Short labels drawn beside a person, from the person the tree is centered on.</summary>
    public static class Kinship
    {
        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Husband</c>.</summary>
        public const string Husband = Prefix + "Kinship.Husband";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Wife</c>.</summary>
        public const string Wife = Prefix + "Kinship.Wife";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Spouse</c>.</summary>
        public const string Spouse = Prefix + "Kinship.Spouse";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Father</c>.</summary>
        public const string Father = Prefix + "Kinship.Father";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Mother</c>.</summary>
        public const string Mother = Prefix + "Kinship.Mother";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Parent</c>.</summary>
        public const string Parent = Prefix + "Kinship.Parent";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Son</c>.</summary>
        public const string Son = Prefix + "Kinship.Son";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Daughter</c>.</summary>
        public const string Daughter = Prefix + "Kinship.Daughter";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Child</c>.</summary>
        public const string Child = Prefix + "Kinship.Child";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Brother</c>.</summary>
        public const string Brother = Prefix + "Kinship.Brother";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Sister</c>.</summary>
        public const string Sister = Prefix + "Kinship.Sister";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Sibling</c>.</summary>
        public const string Sibling = Prefix + "Kinship.Sibling";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Grandfather</c>.</summary>
        public const string Grandfather = Prefix + "Kinship.Grandfather";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Grandmother</c>.</summary>
        public const string Grandmother = Prefix + "Kinship.Grandmother";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Grandparent</c>.</summary>
        public const string Grandparent = Prefix + "Kinship.Grandparent";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Grandson</c>.</summary>
        public const string Grandson = Prefix + "Kinship.Grandson";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Granddaughter</c>.</summary>
        public const string Granddaughter = Prefix + "Kinship.Granddaughter";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Grandchild</c>.</summary>
        public const string Grandchild = Prefix + "Kinship.Grandchild";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Uncle</c>.</summary>
        public const string Uncle = Prefix + "Kinship.Uncle";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Aunt</c>.</summary>
        public const string Aunt = Prefix + "Kinship.Aunt";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.AuntOrUncle</c>.</summary>
        public const string AuntOrUncle = Prefix + "Kinship.AuntOrUncle";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Nephew</c>.</summary>
        public const string Nephew = Prefix + "Kinship.Nephew";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Niece</c>.</summary>
        public const string Niece = Prefix + "Kinship.Niece";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Nibling</c>.</summary>
        public const string Nibling = Prefix + "Kinship.Nibling";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.Cousin</c>.</summary>
        public const string Cousin = Prefix + "Kinship.Cousin";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.SonInLaw</c>.</summary>
        public const string SonInLaw = Prefix + "Kinship.SonInLaw";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.DaughterInLaw</c>.</summary>
        public const string DaughterInLaw = Prefix + "Kinship.DaughterInLaw";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.ChildInLaw</c>.</summary>
        public const string ChildInLaw = Prefix + "Kinship.ChildInLaw";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.FatherInLaw</c>.</summary>
        public const string FatherInLaw = Prefix + "Kinship.FatherInLaw";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.MotherInLaw</c>.</summary>
        public const string MotherInLaw = Prefix + "Kinship.MotherInLaw";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.ParentInLaw</c>.</summary>
        public const string ParentInLaw = Prefix + "Kinship.ParentInLaw";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.BrotherInLaw</c>.</summary>
        public const string BrotherInLaw = Prefix + "Kinship.BrotherInLaw";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.SisterInLaw</c>.</summary>
        public const string SisterInLaw = Prefix + "Kinship.SisterInLaw";

        /// <summary>Catalog key <c>MyWebTree.Core/Kinship.SiblingInLaw</c>.</summary>
        public const string SiblingInLaw = Prefix + "Kinship.SiblingInLaw";
    }

    /// <summary>Messages returned when an edit breaks a family rule.</summary>
    public static class Rules
    {
        /// <summary>Catalog key <c>MyWebTree.Core/Rules.PersonGone</c>.</summary>
        public const string PersonGone = Prefix + "Rules.PersonGone";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.AlreadySpouses</c>.</summary>
        public const string AlreadySpouses = Prefix + "Rules.AlreadySpouses";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.ChooseRelative</c>.</summary>
        public const string ChooseRelative = Prefix + "Rules.ChooseRelative";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.CannotLinkSelf</c>.</summary>
        public const string CannotLinkSelf = Prefix + "Rules.CannotLinkSelf";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.ChooseLink</c>.</summary>
        public const string ChooseLink = Prefix + "Rules.ChooseLink";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.NotLinked</c>.</summary>
        public const string NotLinked = Prefix + "Rules.NotLinked";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.NeedOneOrTwoParents</c>.</summary>
        public const string NeedOneOrTwoParents = Prefix + "Rules.NeedOneOrTwoParents";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.ListsSameParentTwice</c>.</summary>
        public const string ListsSameParentTwice = Prefix + "Rules.ListsSameParentTwice";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.AlreadyHasBirthParents</c>.</summary>
        public const string AlreadyHasBirthParents = Prefix + "Rules.AlreadyHasBirthParents";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.AlreadyHasThatSet</c>.</summary>
        public const string AlreadyHasThatSet = Prefix + "Rules.AlreadyHasThatSet";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.SetGone</c>.</summary>
        public const string SetGone = Prefix + "Rules.SetGone";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.AlreadyParentAndChild</c>.</summary>
        public const string AlreadyParentAndChild = Prefix + "Rules.AlreadyParentAndChild";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.AlreadyHasTwoParents</c>.</summary>
        public const string AlreadyHasTwoParents = Prefix + "Rules.AlreadyHasTwoParents";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.AlreadyHasTwoParentsInThatFamily</c>.</summary>
        public const string AlreadyHasTwoParentsInThatFamily = Prefix + "Rules.AlreadyHasTwoParentsInThatFamily";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.AlreadyHasFather</c>.</summary>
        public const string AlreadyHasFather = Prefix + "Rules.AlreadyHasFather";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.AlreadyHasMother</c>.</summary>
        public const string AlreadyHasMother = Prefix + "Rules.AlreadyHasMother";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.CannotRelateToSelf</c>.</summary>
        public const string CannotRelateToSelf = Prefix + "Rules.CannotRelateToSelf";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.TwoSetsSameId</c>.</summary>
        public const string TwoSetsSameId = Prefix + "Rules.TwoSetsSameId";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.MoreThanTwoParents</c>.</summary>
        public const string MoreThanTwoParents = Prefix + "Rules.MoreThanTwoParents";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.SameSetMoreThanOnce</c>.</summary>
        public const string SameSetMoreThanOnce = Prefix + "Rules.SameSetMoreThanOnce";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.ParentsDatedBeforeBirth</c>.</summary>
        public const string ParentsDatedBeforeBirth = Prefix + "Rules.ParentsDatedBeforeBirth";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.ParentChildBothWays</c>.</summary>
        public const string ParentChildBothWays = Prefix + "Rules.ParentChildBothWays";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.MarriageBothWays</c>.</summary>
        public const string MarriageBothWays = Prefix + "Rules.MarriageBothWays";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.MarriedAndDescended</c>.</summary>
        public const string MarriedAndDescended = Prefix + "Rules.MarriedAndDescended";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.OwnAncestor</c>.</summary>
        public const string OwnAncestor = Prefix + "Rules.OwnAncestor";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.DeathBeforeBirth</c>.</summary>
        public const string DeathBeforeBirth = Prefix + "Rules.DeathBeforeBirth";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.NotLinkedInThatSet</c>.</summary>
        public const string NotLinkedInThatSet = Prefix + "Rules.NotLinkedInThatSet";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.ParentInMoreThanOneSet</c>.</summary>
        public const string ParentInMoreThanOneSet = Prefix + "Rules.ParentInMoreThanOneSet";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.BornBefore</c>.</summary>
        public const string BornBefore = Prefix + "Rules.BornBefore";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.DiedBeforeBorn</c>.</summary>
        public const string DiedBeforeBorn = Prefix + "Rules.DiedBeforeBorn";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.OtherParentGone</c>.</summary>
        public const string OtherParentGone = Prefix + "Rules.OtherParentGone";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.OtherParentMustBeSpouse</c>.</summary>
        public const string OtherParentMustBeSpouse = Prefix + "Rules.OtherParentMustBeSpouse";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.GivePersonAName</c>.</summary>
        public const string GivePersonAName = Prefix + "Rules.GivePersonAName";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.NamesTooLong</c>.</summary>
        public const string NamesTooLong = Prefix + "Rules.NamesTooLong";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.DeathDatedBeforeBirth</c>.</summary>
        public const string DeathDatedBeforeBirth = Prefix + "Rules.DeathDatedBeforeBirth";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.BirthPlaceTooLong</c>.</summary>
        public const string BirthPlaceTooLong = Prefix + "Rules.BirthPlaceTooLong";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.DeathPlaceTooLong</c>.</summary>
        public const string DeathPlaceTooLong = Prefix + "Rules.DeathPlaceTooLong";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.PictureTooLong</c>.</summary>
        public const string PictureTooLong = Prefix + "Rules.PictureTooLong";

        /// <summary>Catalog key <c>MyWebTree.Core/Rules.NotesTooLong</c>.</summary>
        public const string NotesTooLong = Prefix + "Rules.NotesTooLong";
    }

    /// <summary>Fallback sentences when a result has no message of its own.</summary>
    public static class Display
    {
        /// <summary>Catalog key <c>MyWebTree.Core/Display.NoLongerExists</c>.</summary>
        public const string NoLongerExists = Prefix + "Display.NoLongerExists";

        /// <summary>Catalog key <c>MyWebTree.Core/Display.NoPermission</c>.</summary>
        public const string NoPermission = Prefix + "Display.NoPermission";

        /// <summary>Catalog key <c>MyWebTree.Core/Display.SignIn</c>.</summary>
        public const string SignIn = Prefix + "Display.SignIn";

        /// <summary>Catalog key <c>MyWebTree.Core/Display.Conflict</c>.</summary>
        public const string Conflict = Prefix + "Display.Conflict";

        /// <summary>Catalog key <c>MyWebTree.Core/Display.InvalidValues</c>.</summary>
        public const string InvalidValues = Prefix + "Display.InvalidValues";

        /// <summary>Catalog key <c>MyWebTree.Core/Display.Unavailable</c>.</summary>
        public const string Unavailable = Prefix + "Display.Unavailable";

        /// <summary>Catalog key <c>MyWebTree.Core/Display.TryAgain</c>.</summary>
        public const string TryAgain = Prefix + "Display.TryAgain";
    }
}
