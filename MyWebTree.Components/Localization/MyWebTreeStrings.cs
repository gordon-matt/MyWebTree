namespace MyWebTree.Components.Localization;

/// <summary>
/// Catalog keys for the family chart. Each value is a key, not the English text.
/// The invariant text lives in <see cref="LanguagePackInvariant"/>.
/// </summary>
public static class MyWebTreeStrings
{
    /// <summary>Key prefix. The value is <c>MyWebTree/</c>.</summary>
    public const string Prefix = "MyWebTree/";

    /// <summary>Words used in more than one place on the chart.</summary>
    public static class Common
    {
        /// <summary>Catalog key <c>MyWebTree/Common.Save</c>.</summary>
        public const string Save = Prefix + "Common.Save";

        /// <summary>Catalog key <c>MyWebTree/Common.Cancel</c>.</summary>
        public const string Cancel = Prefix + "Common.Cancel";

        /// <summary>Catalog key <c>MyWebTree/Common.Keep</c>.</summary>
        public const string Keep = Prefix + "Common.Keep";

        /// <summary>Catalog key <c>MyWebTree/Common.Delete</c>.</summary>
        public const string Delete = Prefix + "Common.Delete";

        /// <summary>Catalog key <c>MyWebTree/Common.Edit</c>.</summary>
        public const string Edit = Prefix + "Common.Edit";

        /// <summary>Catalog key <c>MyWebTree/Common.Remove</c>.</summary>
        public const string Remove = Prefix + "Common.Remove";

        /// <summary>Catalog key <c>MyWebTree/Common.Unlink</c>.</summary>
        public const string Unlink = Prefix + "Common.Unlink";

        /// <summary>Catalog key <c>MyWebTree/Common.Link</c>.</summary>
        public const string Link = Prefix + "Common.Link";

        /// <summary>Catalog key <c>MyWebTree/Common.Date</c>.</summary>
        public const string Date = Prefix + "Common.Date";

        /// <summary>Catalog key <c>MyWebTree/Common.Year</c>.</summary>
        public const string Year = Prefix + "Common.Year";

        /// <summary>Catalog key <c>MyWebTree/Common.Month</c>.</summary>
        public const string Month = Prefix + "Common.Month";

        /// <summary>Catalog key <c>MyWebTree/Common.Day</c>.</summary>
        public const string Day = Prefix + "Common.Day";

        /// <summary>Catalog key <c>MyWebTree/Common.Open</c>.</summary>
        public const string Open = Prefix + "Common.Open";

        /// <summary>Catalog key <c>MyWebTree/Common.Person</c>.</summary>
        public const string Person = Prefix + "Common.Person";

        /// <summary>Catalog key <c>MyWebTree/Common.TheSelectedPerson</c>.</summary>
        public const string TheSelectedPerson = Prefix + "Common.TheSelectedPerson";

        /// <summary>Catalog key <c>MyWebTree/Common.Them</c>.</summary>
        public const string Them = Prefix + "Common.Them";

        /// <summary>Catalog key <c>MyWebTree/Common.TheOtherParent</c>.</summary>
        public const string TheOtherParent = Prefix + "Common.TheOtherParent";
    }

    /// <summary>The side panel.</summary>
    public static class Panel
    {
        /// <summary>Catalog key <c>MyWebTree/Panel.Family</c>.</summary>
        public const string Family = Prefix + "Panel.Family";

        /// <summary>Catalog key <c>MyWebTree/Panel.SearchTheFamily</c>.</summary>
        public const string SearchTheFamily = Prefix + "Panel.SearchTheFamily";

        /// <summary>Catalog key <c>MyWebTree/Panel.GivenNames</c>.</summary>
        public const string GivenNames = Prefix + "Panel.GivenNames";

        /// <summary>Catalog key <c>MyWebTree/Panel.FamilyName</c>.</summary>
        public const string FamilyName = Prefix + "Panel.FamilyName";

        /// <summary>Catalog key <c>MyWebTree/Panel.FamilyNameComesFirst</c>.</summary>
        public const string FamilyNameComesFirst = Prefix + "Panel.FamilyNameComesFirst";

        /// <summary>Catalog key <c>MyWebTree/Panel.Gender</c>.</summary>
        public const string Gender = Prefix + "Panel.Gender";

        /// <summary>Catalog key <c>MyWebTree/Panel.Unknown</c>.</summary>
        public const string Unknown = Prefix + "Panel.Unknown";

        /// <summary>Catalog key <c>MyWebTree/Panel.Male</c>.</summary>
        public const string Male = Prefix + "Panel.Male";

        /// <summary>Catalog key <c>MyWebTree/Panel.Female</c>.</summary>
        public const string Female = Prefix + "Panel.Female";

        /// <summary>Catalog key <c>MyWebTree/Panel.OtherParent</c>.</summary>
        public const string OtherParent = Prefix + "Panel.OtherParent";

        /// <summary>Catalog key <c>MyWebTree/Panel.JustThisParent</c>.</summary>
        public const string JustThisParent = Prefix + "Panel.JustThisParent";

        /// <summary>Catalog key <c>MyWebTree/Panel.BornYear</c>.</summary>
        public const string BornYear = Prefix + "Panel.BornYear";

        /// <summary>Catalog key <c>MyWebTree/Panel.DiedYear</c>.</summary>
        public const string DiedYear = Prefix + "Panel.DiedYear";

        /// <summary>Catalog key <c>MyWebTree/Panel.BirthPlace</c>.</summary>
        public const string BirthPlace = Prefix + "Panel.BirthPlace";

        /// <summary>Catalog key <c>MyWebTree/Panel.DeathPlace</c>.</summary>
        public const string DeathPlace = Prefix + "Panel.DeathPlace";

        /// <summary>Catalog key <c>MyWebTree/Panel.PictureAddress</c>.</summary>
        public const string PictureAddress = Prefix + "Panel.PictureAddress";

        /// <summary>Catalog key <c>MyWebTree/Panel.ChoosePicture</c>.</summary>
        public const string ChoosePicture = Prefix + "Panel.ChoosePicture";

        /// <summary>Catalog key <c>MyWebTree/Panel.Notes</c>.</summary>
        public const string Notes = Prefix + "Panel.Notes";

        /// <summary>Catalog key <c>MyWebTree/Panel.Selected</c>.</summary>
        public const string Selected = Prefix + "Panel.Selected";

        /// <summary>Catalog key <c>MyWebTree/Panel.Born</c>.</summary>
        public const string Born = Prefix + "Panel.Born";

        /// <summary>Catalog key <c>MyWebTree/Panel.Died</c>.</summary>
        public const string Died = Prefix + "Panel.Died";

        /// <summary>Catalog key <c>MyWebTree/Panel.Center</c>.</summary>
        public const string Center = Prefix + "Panel.Center";

        /// <summary>Catalog key <c>MyWebTree/Panel.RemovePerson</c>.</summary>
        public const string RemovePerson = Prefix + "Panel.RemovePerson";

        /// <summary>Catalog key <c>MyWebTree/Panel.Families</c>.</summary>
        public const string Families = Prefix + "Panel.Families";

        /// <summary>Catalog key <c>MyWebTree/Panel.Parents</c>.</summary>
        public const string Parents = Prefix + "Panel.Parents";

        /// <summary>Catalog key <c>MyWebTree/Panel.TypeOfFamily</c>.</summary>
        public const string TypeOfFamily = Prefix + "Panel.TypeOfFamily";

        /// <summary>Catalog key <c>MyWebTree/Panel.Birth</c>.</summary>
        public const string Birth = Prefix + "Panel.Birth";

        /// <summary>Catalog key <c>MyWebTree/Panel.Adopted</c>.</summary>
        public const string Adopted = Prefix + "Panel.Adopted";

        /// <summary>Catalog key <c>MyWebTree/Panel.Foster</c>.</summary>
        public const string Foster = Prefix + "Panel.Foster";

        /// <summary>Catalog key <c>MyWebTree/Panel.Primary</c>.</summary>
        public const string Primary = Prefix + "Panel.Primary";

        /// <summary>Catalog key <c>MyWebTree/Panel.DrawnByDefault</c>.</summary>
        public const string DrawnByDefault = Prefix + "Panel.DrawnByDefault";

        /// <summary>Catalog key <c>MyWebTree/Panel.Showing</c>.</summary>
        public const string Showing = Prefix + "Panel.Showing";

        /// <summary>Catalog key <c>MyWebTree/Panel.DrawnInTheTreeNow</c>.</summary>
        public const string DrawnInTheTreeNow = Prefix + "Panel.DrawnInTheTreeNow";

        /// <summary>Catalog key <c>MyWebTree/Panel.UnlinkPeople</c>.</summary>
        public const string UnlinkPeople = Prefix + "Panel.UnlinkPeople";

        /// <summary>Catalog key <c>MyWebTree/Panel.ShowInTree</c>.</summary>
        public const string ShowInTree = Prefix + "Panel.ShowInTree";

        /// <summary>Catalog key <c>MyWebTree/Panel.MakePrimary</c>.</summary>
        public const string MakePrimary = Prefix + "Panel.MakePrimary";

        /// <summary>Catalog key <c>MyWebTree/Panel.RemoveFamily</c>.</summary>
        public const string RemoveFamily = Prefix + "Panel.RemoveFamily";

        /// <summary>Catalog key <c>MyWebTree/Panel.Add</c>.</summary>
        public const string Add = Prefix + "Panel.Add";

        /// <summary>Catalog key <c>MyWebTree/Panel.Father</c>.</summary>
        public const string Father = Prefix + "Panel.Father";

        /// <summary>Catalog key <c>MyWebTree/Panel.Mother</c>.</summary>
        public const string Mother = Prefix + "Panel.Mother";

        /// <summary>Catalog key <c>MyWebTree/Panel.Spouse</c>.</summary>
        public const string Spouse = Prefix + "Panel.Spouse";

        /// <summary>Catalog key <c>MyWebTree/Panel.Son</c>.</summary>
        public const string Son = Prefix + "Panel.Son";

        /// <summary>Catalog key <c>MyWebTree/Panel.Daughter</c>.</summary>
        public const string Daughter = Prefix + "Panel.Daughter";

        /// <summary>Catalog key <c>MyWebTree/Panel.Parent</c>.</summary>
        public const string Parent = Prefix + "Panel.Parent";

        /// <summary>Catalog key <c>MyWebTree/Panel.Child</c>.</summary>
        public const string Child = Prefix + "Panel.Child";

        /// <summary>Catalog key <c>MyWebTree/Panel.ChildOfType</c>.</summary>
        public const string ChildOfType = Prefix + "Panel.ChildOfType";

        /// <summary>Catalog key <c>MyWebTree/Panel.ChooseAnother</c>.</summary>
        public const string ChooseAnother = Prefix + "Panel.ChooseAnother";

        /// <summary>Catalog key <c>MyWebTree/Panel.Tree</c>.</summary>
        public const string Tree = Prefix + "Panel.Tree";

        /// <summary>Catalog key <c>MyWebTree/Panel.NoOneSelected</c>.</summary>
        public const string NoOneSelected = Prefix + "Panel.NoOneSelected";

        /// <summary>Catalog key <c>MyWebTree/Panel.ClickACard</c>.</summary>
        public const string ClickACard = Prefix + "Panel.ClickACard";

        /// <summary>Catalog key <c>MyWebTree/Panel.FamilyChooser</c>.</summary>
        public const string FamilyChooser = Prefix + "Panel.FamilyChooser";

        /// <summary>Catalog key <c>MyWebTree/Panel.AddToTheFamily</c>.</summary>
        public const string AddToTheFamily = Prefix + "Panel.AddToTheFamily";

        /// <summary>Catalog key <c>MyWebTree/Panel.ANewFamily</c>.</summary>
        public const string ANewFamily = Prefix + "Panel.ANewFamily";

        /// <summary>Catalog key <c>MyWebTree/Panel.ParentType</c>.</summary>
        public const string ParentType = Prefix + "Panel.ParentType";

        /// <summary>Catalog key <c>MyWebTree/Panel.TypeOfTheNewFamily</c>.</summary>
        public const string TypeOfTheNewFamily = Prefix + "Panel.TypeOfTheNewFamily";
    }

    /// <summary>The chart toolbar and empty state.</summary>
    public static class Chart
    {
        /// <summary>Catalog key <c>MyWebTree/Chart.Undo</c>.</summary>
        public const string Undo = Prefix + "Chart.Undo";

        /// <summary>Catalog key <c>MyWebTree/Chart.Redo</c>.</summary>
        public const string Redo = Prefix + "Chart.Redo";

        /// <summary>Catalog key <c>MyWebTree/Chart.GenerationsOfAncestors</c>.</summary>
        public const string GenerationsOfAncestors = Prefix + "Chart.GenerationsOfAncestors";

        /// <summary>Catalog key <c>MyWebTree/Chart.FewerAncestors</c>.</summary>
        public const string FewerAncestors = Prefix + "Chart.FewerAncestors";

        /// <summary>Catalog key <c>MyWebTree/Chart.MoreAncestors</c>.</summary>
        public const string MoreAncestors = Prefix + "Chart.MoreAncestors";

        /// <summary>Catalog key <c>MyWebTree/Chart.GenerationsOfDescendants</c>.</summary>
        public const string GenerationsOfDescendants = Prefix + "Chart.GenerationsOfDescendants";

        /// <summary>Catalog key <c>MyWebTree/Chart.FewerDescendants</c>.</summary>
        public const string FewerDescendants = Prefix + "Chart.FewerDescendants";

        /// <summary>Catalog key <c>MyWebTree/Chart.MoreDescendants</c>.</summary>
        public const string MoreDescendants = Prefix + "Chart.MoreDescendants";

        /// <summary>Catalog key <c>MyWebTree/Chart.HideSiblings</c>.</summary>
        public const string HideSiblings = Prefix + "Chart.HideSiblings";

        /// <summary>Catalog key <c>MyWebTree/Chart.ShowSiblings</c>.</summary>
        public const string ShowSiblings = Prefix + "Chart.ShowSiblings";

        /// <summary>Catalog key <c>MyWebTree/Chart.WhichAncestors</c>.</summary>
        public const string WhichAncestors = Prefix + "Chart.WhichAncestors";

        /// <summary>Catalog key <c>MyWebTree/Chart.BothSides</c>.</summary>
        public const string BothSides = Prefix + "Chart.BothSides";

        /// <summary>Catalog key <c>MyWebTree/Chart.FathersLine</c>.</summary>
        public const string FathersLine = Prefix + "Chart.FathersLine";

        /// <summary>Catalog key <c>MyWebTree/Chart.BloodRelatives</c>.</summary>
        public const string BloodRelatives = Prefix + "Chart.BloodRelatives";

        /// <summary>Catalog key <c>MyWebTree/Chart.BloodRelativesTitle</c>.</summary>
        public const string BloodRelativesTitle = Prefix + "Chart.BloodRelativesTitle";

        /// <summary>Catalog key <c>MyWebTree/Chart.Vertical</c>.</summary>
        public const string Vertical = Prefix + "Chart.Vertical";

        /// <summary>Catalog key <c>MyWebTree/Chart.Horizontal</c>.</summary>
        public const string Horizontal = Prefix + "Chart.Horizontal";

        /// <summary>Catalog key <c>MyWebTree/Chart.SwitchOrientation</c>.</summary>
        public const string SwitchOrientation = Prefix + "Chart.SwitchOrientation";

        /// <summary>Catalog key <c>MyWebTree/Chart.ZoomOut</c>.</summary>
        public const string ZoomOut = Prefix + "Chart.ZoomOut";

        /// <summary>Catalog key <c>MyWebTree/Chart.ZoomIn</c>.</summary>
        public const string ZoomIn = Prefix + "Chart.ZoomIn";

        /// <summary>Catalog key <c>MyWebTree/Chart.Fit</c>.</summary>
        public const string Fit = Prefix + "Chart.Fit";

        /// <summary>Catalog key <c>MyWebTree/Chart.EmptyTitle</c>.</summary>
        public const string EmptyTitle = Prefix + "Chart.EmptyTitle";

        /// <summary>Catalog key <c>MyWebTree/Chart.EmptyBody</c>.</summary>
        public const string EmptyBody = Prefix + "Chart.EmptyBody";

        /// <summary>Catalog key <c>MyWebTree/Chart.AddSomeone</c>.</summary>
        public const string AddSomeone = Prefix + "Chart.AddSomeone";

        /// <summary>Catalog key <c>MyWebTree/Chart.SwitchToThisFamily</c>.</summary>
        public const string SwitchToThisFamily = Prefix + "Chart.SwitchToThisFamily";

        /// <summary>Catalog key <c>MyWebTree/Chart.ShowUnderThisFamily</c>.</summary>
        public const string ShowUnderThisFamily = Prefix + "Chart.ShowUnderThisFamily";

        /// <summary>Catalog key <c>MyWebTree/Chart.SeeAlso</c>.</summary>
        public const string SeeAlso = Prefix + "Chart.SeeAlso";

        /// <summary>Catalog key <c>MyWebTree/Chart.SeeAlsoTitle</c>.</summary>
        public const string SeeAlsoTitle = Prefix + "Chart.SeeAlsoTitle";

        /// <summary>Catalog key <c>MyWebTree/Chart.FamiliesCount</c>.</summary>
        public const string FamiliesCount = Prefix + "Chart.FamiliesCount";

        /// <summary>Catalog key <c>MyWebTree/Chart.HasFamilies</c>.</summary>
        public const string HasFamilies = Prefix + "Chart.HasFamilies";

        /// <summary>Catalog key <c>MyWebTree/Chart.FamiliesOf</c>.</summary>
        public const string FamiliesOf = Prefix + "Chart.FamiliesOf";

        /// <summary>Catalog key <c>MyWebTree/Chart.AddFather</c>.</summary>
        public const string AddFather = Prefix + "Chart.AddFather";

        /// <summary>Catalog key <c>MyWebTree/Chart.AddMother</c>.</summary>
        public const string AddMother = Prefix + "Chart.AddMother";

        /// <summary>Catalog key <c>MyWebTree/Chart.AddSpouse</c>.</summary>
        public const string AddSpouse = Prefix + "Chart.AddSpouse";

        /// <summary>Catalog key <c>MyWebTree/Chart.AddChild</c>.</summary>
        public const string AddChild = Prefix + "Chart.AddChild";

        /// <summary>Catalog key <c>MyWebTree/Chart.AddPerson</c>.</summary>
        public const string AddPerson = Prefix + "Chart.AddPerson";

        /// <summary>Catalog key <c>MyWebTree/Chart.AddRelative</c>.</summary>
        public const string AddRelative = Prefix + "Chart.AddRelative";

        /// <summary>Catalog key <c>MyWebTree/Chart.AddSon</c>.</summary>
        public const string AddSon = Prefix + "Chart.AddSon";

        /// <summary>Catalog key <c>MyWebTree/Chart.AddDaughter</c>.</summary>
        public const string AddDaughter = Prefix + "Chart.AddDaughter";

        /// <summary>Catalog key <c>MyWebTree/Chart.StubHere</c>.</summary>
        public const string StubHere = Prefix + "Chart.StubHere";

        /// <summary>Catalog key <c>MyWebTree/Chart.StubHereAndElsewhere</c>.</summary>
        public const string StubHereAndElsewhere = Prefix + "Chart.StubHereAndElsewhere";

        /// <summary>Catalog key <c>MyWebTree/Chart.ParentOf</c>.</summary>
        public const string ParentOf = Prefix + "Chart.ParentOf";

        /// <summary>Catalog key <c>MyWebTree/Chart.SpouseOf</c>.</summary>
        public const string SpouseOf = Prefix + "Chart.SpouseOf";

        /// <summary>Catalog key <c>MyWebTree/Chart.ChildOf</c>.</summary>
        public const string ChildOf = Prefix + "Chart.ChildOf";

        /// <summary>Catalog key <c>MyWebTree/Chart.LinkParentTitle</c>.</summary>
        public const string LinkParentTitle = Prefix + "Chart.LinkParentTitle";

        /// <summary>Catalog key <c>MyWebTree/Chart.LinkSpouseTitle</c>.</summary>
        public const string LinkSpouseTitle = Prefix + "Chart.LinkSpouseTitle";

        /// <summary>Catalog key <c>MyWebTree/Chart.LinkChildTitle</c>.</summary>
        public const string LinkChildTitle = Prefix + "Chart.LinkChildTitle";

        /// <summary>Catalog key <c>MyWebTree/Chart.ClickParent</c>.</summary>
        public const string ClickParent = Prefix + "Chart.ClickParent";

        /// <summary>Catalog key <c>MyWebTree/Chart.ClickSpouse</c>.</summary>
        public const string ClickSpouse = Prefix + "Chart.ClickSpouse";

        /// <summary>Catalog key <c>MyWebTree/Chart.ClickChild</c>.</summary>
        public const string ClickChild = Prefix + "Chart.ClickChild";

        /// <summary>Catalog key <c>MyWebTree/Chart.ClickOther</c>.</summary>
        public const string ClickOther = Prefix + "Chart.ClickOther";

        /// <summary>Catalog key <c>MyWebTree/Chart.MakeParent</c>.</summary>
        public const string MakeParent = Prefix + "Chart.MakeParent";

        /// <summary>Catalog key <c>MyWebTree/Chart.LinkSpouse</c>.</summary>
        public const string LinkSpouse = Prefix + "Chart.LinkSpouse";

        /// <summary>Catalog key <c>MyWebTree/Chart.MakeChild</c>.</summary>
        public const string MakeChild = Prefix + "Chart.MakeChild";

        /// <summary>Catalog key <c>MyWebTree/Chart.LinkTheseTwo</c>.</summary>
        public const string LinkTheseTwo = Prefix + "Chart.LinkTheseTwo";

        /// <summary>Catalog key <c>MyWebTree/Chart.AlsoSpouses</c>.</summary>
        public const string AlsoSpouses = Prefix + "Chart.AlsoSpouses";

        /// <summary>Catalog key <c>MyWebTree/Chart.ConfirmLink</c>.</summary>
        public const string ConfirmLink = Prefix + "Chart.ConfirmLink";
    }

    /// <summary>Dates the editor refuses before they are saved.</summary>
    public static class Dates
    {
        /// <summary>Catalog key <c>MyWebTree/Dates.UseADateLike</c>.</summary>
        public const string UseADateLike = Prefix + "Dates.UseADateLike";

        /// <summary>Catalog key <c>MyWebTree/Dates.BirthNeedsYear</c>.</summary>
        public const string BirthNeedsYear = Prefix + "Dates.BirthNeedsYear";

        /// <summary>Catalog key <c>MyWebTree/Dates.DeathNeedsYear</c>.</summary>
        public const string DeathNeedsYear = Prefix + "Dates.DeathNeedsYear";

        /// <summary>Catalog key <c>MyWebTree/Dates.BirthNotReal</c>.</summary>
        public const string BirthNotReal = Prefix + "Dates.BirthNotReal";

        /// <summary>Catalog key <c>MyWebTree/Dates.DeathNotReal</c>.</summary>
        public const string DeathNotReal = Prefix + "Dates.DeathNotReal";
    }
}
