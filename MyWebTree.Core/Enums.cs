namespace MyWebTree;

/// <summary>How a person is recorded. It chooses father, mother, son, and daughter labels.</summary>
public enum Gender
{
    /// <summary>Not recorded.</summary>
    Unknown = 0,
    /// <summary>Male.</summary>
    Male = 1,
    /// <summary>Female.</summary>
    Female = 2,
}

/// <summary>
/// A stored link between two people. Spouse rows are kept once. Parent rows are no longer written: a person's
/// parents live in their parent sets. The value stays so a database from before parent sets can still be migrated.
/// </summary>
public enum RelationshipKind
{
    /// <summary>
    /// The parent value. Only found in a database that has not been migrated to parent sets yet.
    /// </summary>
    Parent = 0,
    /// <summary>A spouse. Stored once, from the lower person id to the higher one.</summary>
    Spouse = 1,
}

/// <summary>Who is being added, from the point of view of the person already in the tree.</summary>
public enum RelativeKind
{
    /// <summary>A father. A second father in the same set is refused.</summary>
    Father,
    /// <summary>A mother. A second mother in the same set is refused.</summary>
    Mother,
    /// <summary>A spouse.</summary>
    Spouse,
    /// <summary>A son.</summary>
    Son,
    /// <summary>A daughter.</summary>
    Daughter,
    /// <summary>A child whose gender is not set by the choice.</summary>
    Child,
}

/// <summary>How an existing person relates to the one already selected.</summary>
public enum LinkKind
{
    /// <summary>The other person is a parent of the selected person.</summary>
    Parent,

    /// <summary>The other person is a spouse of the selected person.</summary>
    Spouse,

    /// <summary>The other person is a child of the selected person.</summary>
    Child,
}

/// <summary>How a child came to be parented by one set of parents. Only these three are supported.</summary>
public enum ParentageType
{
    /// <summary>The parents the child was born to.</summary>
    Birth = 0,

    /// <summary>The parents who legally adopted the child.</summary>
    Adopted = 1,

    /// <summary>The parents who fostered the child.</summary>
    Foster = 2,
}

/// <summary>A dashed card the layout inserts so a missing relative can be added in place.</summary>
public enum PlaceholderKind
{
    /// <summary>A dashed card for adding a father.</summary>
    Father,
    /// <summary>A dashed card for adding a mother.</summary>
    Mother,
    /// <summary>A dashed card for adding a spouse.</summary>
    Spouse,
    /// <summary>A dashed card for adding a child.</summary>
    Child,
}

/// <summary>Whether the chart runs down the page or across it.</summary>
public enum TreeOrientation
{
    /// <summary>Ancestors above and descendants below.</summary>
    Vertical,
    /// <summary>The same arrangement turned on its side.</summary>
    Horizontal,
}

/// <summary>Which ancestors are drawn above the focus person.</summary>
public enum LineageScope
{
    /// <summary>Both parents, and each of their ancestors.</summary>
    Bilateral,

    /// <summary>The father's line. When there is no father, the other parent is used.</summary>
    Patrilineal,
}
