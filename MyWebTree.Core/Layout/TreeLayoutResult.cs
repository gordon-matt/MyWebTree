namespace MyWebTree.Layout;

/// <summary>One card in a finished drawing, in pixels from the top left of the chart.</summary>
/// <param name="Id">The card id. A stub's id is not the person's id.</param>
/// <param name="X">The left edge, in pixels.</param>
/// <param name="Y">The top edge, in pixels.</param>
/// <param name="IsPlaceholder"><see langword="true"/> for a dashed add-relative card.</param>
/// <param name="Placeholder">Which relative a dashed card offers, or <see langword="null"/>.</param>
/// <param name="RelatesToId">The person a dashed card would be attached to, or <see langword="null"/>.</param>
/// <param name="IsStub">True for a stub: one card under parents the person is not currently shown with.</param>
/// <param name="PersonId">The real person. It is the same as <paramref name="Id"/> except on a stub, and null on a placeholder.</param>
/// <param name="ParentType">The type of the set of parents drawn above this card.</param>
/// <param name="ParentSetId">The set of parents drawn above this card (the stub's own set for a stub), or null.</param>
/// <param name="ParentSetCount">How many sets of parents the person has.</param>
/// <param name="SeeAlso">True for a stub whose real person is also drawn elsewhere in the chart.</param>
public sealed record TreeCard(
    string Id,
    double X,
    double Y,
    bool IsPlaceholder,
    PlaceholderKind? Placeholder,
    string? RelatesToId,
    bool IsStub = false,
    string? PersonId = null,
    ParentageType ParentType = ParentageType.Birth,
    string? ParentSetId = null,
    int ParentSetCount = 0,
    bool SeeAlso = false);

/// <summary>One line in a finished drawing, in pixels.</summary>
/// <param name="X1">The start, horizontally.</param>
/// <param name="Y1">The start, vertically.</param>
/// <param name="X2">The end, horizontally.</param>
/// <param name="Y2">The end, vertically.</param>
/// <param name="Dashed">True when the line leads to or from a placeholder card (a relative who is not in the tree yet).</param>
/// <param name="Type">How the child on this line was parented. Birth is drawn solid, adopted dashed, foster dotted.</param>
public sealed record TreeLink(double X1, double Y1, double X2, double Y2, bool Dashed, ParentageType Type = ParentageType.Birth);

/// <summary>A finished drawing of one view of a family.</summary>
/// <param name="FocusId">The person the chart was built around, or <see langword="null"/> when there was nobody to draw.</param>
/// <param name="Cards">Every card, including dashed add-relative cards and stubs.</param>
/// <param name="Links">The lines between cards.</param>
/// <param name="Kinship">A short label for each drawn person, keyed by person id, as seen from <paramref name="FocusId"/>.</param>
/// <param name="Width">The width of the drawing, in pixels.</param>
/// <param name="Height">The height of the drawing, in pixels.</param>
public sealed record TreeLayoutResult(
    string? FocusId,
    IReadOnlyList<TreeCard> Cards,
    IReadOnlyList<TreeLink> Links,
    IReadOnlyDictionary<string, string> Kinship,
    double Width,
    double Height)
{
    /// <summary>A drawing with no cards, used when there is nobody to place.</summary>
    public static TreeLayoutResult Empty { get; } = new(null, [], [], new Dictionary<string, string>(), 0, 0);
}
