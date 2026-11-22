namespace MyWebTree.Models;

/// <summary>One row of the tree list, without the people.</summary>
/// <param name="Id">The stored identifier.</param>
/// <param name="Name">The tree name.</param>
/// <param name="Description">Optional text, or <see langword="null"/>.</param>
/// <param name="PeopleCount">How many people the tree has.</param>
/// <param name="UpdatedAtUtc">When the tree was last saved, in UTC.</param>
public sealed record FamilyTreeSummary(int Id, string Name, string? Description, int PeopleCount, DateTime UpdatedAtUtc);

/// <summary>A stored tree and every person in it.</summary>
/// <param name="Id">The stored identifier.</param>
/// <param name="Name">The tree name.</param>
/// <param name="Description">Optional text, or <see langword="null"/>.</param>
/// <param name="FocusPersonId">Who the chart is centered on, or <see langword="null"/>.</param>
/// <param name="People">Every person, with spouse and parent links. Placeholder cards are not stored.</param>
public sealed record FamilyTreeDetail(
    int Id,
    string Name,
    string? Description,
    string? FocusPersonId,
    IReadOnlyList<PersonData> People);

/// <summary>The details of one person, without their relatives. Adding and editing both use this.</summary>
public sealed record PersonWriteModel
{
    /// <summary>Unknown, male, or female. It chooses father, mother, son, and daughter labels.</summary>
    public Gender Gender { get; init; }

    /// <summary>Given names, as typed. At most 200 characters, and blank only when <see cref="FamilyName"/> is set.</summary>
    public string GivenNames { get; init; } = string.Empty;

    /// <summary>The family name, as typed. At most 200 characters.</summary>
    public string FamilyName { get; init; } = string.Empty;

    /// <summary>
    /// When set, the family name is shown before the given names.
    /// </summary>
    public bool IsFamilyNameFirst { get; init; }

    /// <summary>When the person was born, as much of the date as is known.</summary>
    public PartialDate? BirthDate { get; init; }

    /// <summary>When the person died. A date earlier than the birth is refused.</summary>
    public PartialDate? DeathDate { get; init; }

    /// <summary>Where the person was born. At most 200 characters.</summary>
    public string? BirthPlace { get; init; }

    /// <summary>Where the person died. At most 200 characters.</summary>
    public string? DeathPlace { get; init; }

    /// <summary>An image address. The component does not read the file. At most 500 characters.</summary>
    public string? AvatarUrl { get; init; }

    /// <summary>Free text. At most 4000 characters.</summary>
    public string? Notes { get; init; }
}

/// <summary>A new person and how they relate to someone already in the tree.</summary>
public sealed record AddRelativeRequest
{
    /// <summary>The person already in the tree.</summary>
    public required string RelatesToPersonId { get; init; }

    /// <summary>How the new person relates to <see cref="RelatesToPersonId"/>.</summary>
    public required RelativeKind Kind { get; init; }

    /// <summary>The other parent, when the new person is a child and more than one spouse could be.</summary>
    public string? OtherParentId { get; init; }

    /// <summary>The new person's details.</summary>
    public required PersonWriteModel Person { get; init; }

    /// <summary>
    /// Which set of parents a new father or mother joins. Leave it null to use the person's primary set,
    /// or to start a primary birth set when they have none.
    /// </summary>
    public ParentSetTarget? ParentSet { get; init; }
}

/// <summary>Why <see cref="FamilyTreeChange"/> was raised, so a host can save one edit instead of replacing the graph.</summary>
public enum FamilyTreeChangeKind
{
    /// <summary>Undo, redo, or any other case where <see cref="FamilyTreeChange.People"/> is the whole graph.</summary>
    Snapshot,

    /// <summary><see cref="FamilyTreeChange.PersonId"/> was added, including the links on that card.</summary>
    Added,

    /// <summary>Names, dates, places, picture, or notes changed on <see cref="FamilyTreeChange.PersonId"/>. Links did not.</summary>
    Updated,

    /// <summary><see cref="FamilyTreeChange.PersonId"/> was removed and unlinked. Relatives stay.</summary>
    Removed,

    /// <summary>
    /// The link between <see cref="FamilyTreeChange.PersonId"/> and <see cref="FamilyTreeChange.OtherPersonId"/> was removed.
    /// Neither person was deleted. For a parent link, <see cref="FamilyTreeChange.ParentSetId"/> and
    /// <see cref="FamilyTreeChange.Type"/> name the set the parent was taken out of. A set left with nobody in it
    /// is gone from <see cref="FamilyTreeChange.People"/>.
    /// </summary>
    Unlinked,

    /// <summary>
    /// A link was added between <see cref="FamilyTreeChange.PersonId"/> (the person who was selected)
    /// and <see cref="FamilyTreeChange.OtherPersonId"/> (the person who was clicked).
    /// <see cref="FamilyTreeChange.Link"/> says how the second person relates to the first.
    /// A parent who joined a set the child already had is reported here, with
    /// <see cref="FamilyTreeChange.ParentSetId"/> and <see cref="FamilyTreeChange.Type"/> naming that set.
    /// A parent who started a new set is reported as <see cref="ParentSetAdded"/> instead.
    /// Nobody was created or deleted.
    /// </summary>
    Linked,

    /// <summary>The centered person changed. Nobody's data changed.</summary>
    FocusChanged,

    /// <summary>
    /// A new set of parents was started for <see cref="FamilyTreeChange.PersonId"/> (the child) by linking an
    /// existing person as a parent. <see cref="FamilyTreeChange.OtherPersonId"/> is that parent, and
    /// <see cref="FamilyTreeChange.ParentSetId"/> and <see cref="FamilyTreeChange.Type"/> describe the set.
    /// A new person added as a father or mother is reported as <see cref="Added"/>.
    /// </summary>
    ParentSetAdded,

    /// <summary>
    /// The type, the date, or the primary flag of a set of parents changed. <see cref="FamilyTreeChange.PersonId"/> is the child.
    /// When another set stopped being primary, read it from <see cref="FamilyTreeChange.People"/>.
    /// </summary>
    ParentSetUpdated,

    /// <summary>A whole set of parents was removed from <see cref="FamilyTreeChange.PersonId"/> (the child). The parents stay.</summary>
    ParentSetRemoved,
}

/// <summary>
/// What the tree UI hands back after an edit, an undo, or a change of focus.
/// <see cref="ParentSetId"/> and <see cref="Type"/> are filled for <see cref="FamilyTreeChangeKind.Linked"/> and
/// <see cref="FamilyTreeChangeKind.Unlinked"/> when the link is a parent link, and for the three <c>ParentSet*</c> kinds.
/// A set id is only unique among the sets of one child, so read it together with the child.
/// </summary>
/// <param name="People">The whole graph after the edit.</param>
/// <param name="FocusPersonId">Who the chart is centered on.</param>
/// <param name="Kind">Why the change was raised. Defaults to a full snapshot.</param>
/// <param name="PersonId">The person the edit is about, when there is one.</param>
/// <param name="OtherPersonId">The other person of a link.</param>
/// <param name="Link">How <paramref name="OtherPersonId"/> relates to <paramref name="PersonId"/>.</param>
/// <param name="ParentSetId">The set, for a parent link and for the parent-set changes. Read it with the child.</param>
/// <param name="Type">The type of that set.</param>
public sealed record FamilyTreeChange(
    IReadOnlyList<PersonData> People,
    string? FocusPersonId,
    FamilyTreeChangeKind Kind = FamilyTreeChangeKind.Snapshot,
    string? PersonId = null,
    string? OtherPersonId = null,
    LinkKind? Link = null,
    string? ParentSetId = null,
    ParentageType? Type = null);
/// <summary>Generations of ancestors and descendants the tree is showing. Raised when the user changes either.</summary>
/// <param name="Ancestry">Generations shown above the focus person.</param>
/// <param name="Progeny">Generations shown below the focus person.</param>
public sealed record TreeDepths(int Ancestry, int Progeny);

/// <summary>
/// The toolbar choices a host can remember: how many generations, whether siblings are shown,
/// which side of the family, whether the chart runs down or across, and whether adopted and foster links are hidden.
/// </summary>
/// <param name="Ancestry">Generations shown above the focus person.</param>
/// <param name="Progeny">Generations shown below the focus person.</param>
/// <param name="ShowSiblings"><see langword="true"/> when brothers and sisters are drawn beside the focus person.</param>
/// <param name="Lineage">Both sides of the family, or only the father's line.</param>
/// <param name="Orientation">Down the page, or across it.</param>
/// <param name="BloodRelativesOnly"><see langword="true"/> when adopted and foster links, and people reachable only through them, are hidden.</param>
public sealed record TreeView(
    int Ancestry,
    int Progeny,
    bool ShowSiblings,
    LineageScope Lineage,
    TreeOrientation Orientation,
    bool BloodRelativesOnly = false);

/// <summary>Passed to a host that wants to supply a picture instead of a pasted address.</summary>
/// <param name="PersonId">The person being edited, or <see langword="null"/> when they have not been saved yet.</param>
/// <param name="CurrentUrl">The address already stored, or <see langword="null"/>.</param>
public sealed record AvatarRequest(string? PersonId, string? CurrentUrl);
