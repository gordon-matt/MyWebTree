namespace MyWebTree.Models;

/// <summary>
/// One person and the ids of the people around them. Ids are strings so a layout can
/// also carry placeholder cards that have never been saved.
/// </summary>
public sealed record PersonData
{
    /// <summary>The person's id. A stored person uses the database id. A placeholder uses an id that was never saved.</summary>
    public required string Id { get; init; }

    /// <summary>Unknown, male, or female.</summary>
    public Gender Gender { get; init; }

    /// <summary>Given names, as stored. They are not capitalized for display.</summary>
    public string GivenNames { get; init; } = string.Empty;

    /// <summary>The family name, as stored.</summary>
    public string FamilyName { get; init; } = string.Empty;

    /// <summary>
    /// When set, <see cref="DisplayName"/> puts the family name before the given names.
    /// </summary>
    public bool IsFamilyNameFirst { get; init; }

    /// <summary>When the person was born, as much of the date as is known.</summary>
    public PartialDate? BirthDate { get; init; }

    /// <summary>When the person died, as much of the date as is known.</summary>
    public PartialDate? DeathDate { get; init; }

    /// <summary>Where the person was born.</summary>
    public string? BirthPlace { get; init; }

    /// <summary>Where the person died.</summary>
    public string? DeathPlace { get; init; }

    /// <summary>An image address, or <see langword="null"/> when there is no picture.</summary>
    public string? AvatarUrl { get; init; }

    /// <summary>Free text kept with the person.</summary>
    public string? Notes { get; init; }

    /// <summary><see langword="true"/> for a dashed add-relative card. Those cards are not people and are not saved.</summary>
    public bool IsPlaceholder { get; init; }

    /// <summary>Which relative the dashed card offers, or <see langword="null"/> for a real person.</summary>
    public PlaceholderKind? Placeholder { get; init; }

    /// <summary>The person a placeholder card would be attached to.</summary>
    public string? PlaceholderForId { get; init; }

    /// <summary>
    /// Gets or sets the parents. When <see cref="ParentSets"/> is used this always equals the members of the
    /// primary set, and a host should treat it as read-only derived data.
    /// </summary>
    public IReadOnlyList<string> Parents { get; init; } = [];

    /// <summary>
    /// Gets or sets every set of parents this person has. A host that only knows <see cref="Parents"/> can leave
    /// this empty: <see cref="Parents"/> is then read as one primary <see cref="ParentageType.Birth"/> set.
    /// </summary>
    public IReadOnlyList<ParentSetData> ParentSets { get; init; } = [];

    /// <summary>Spouse ids, in both directions. A person lists every spouse, and each spouse lists them.</summary>
    public IReadOnlyList<string> Spouses { get; init; } = [];

    /// <summary>
    /// Gets or sets the children. This lists every child the person has in any set, whether the child's
    /// set with them is birth, adopted, or foster. The child's own <see cref="ParentSets"/> says which kind.
    /// </summary>
    public IReadOnlyList<string> Children { get; init; } = [];

    /// <summary>
    /// The name in this person's order, without capitalizing the family name. A host that capitalizes
    /// passes the setting to <see cref="FormatName"/>.
    /// </summary>
    public string DisplayName => FormatName(capitalizeFamilyName: false);

    /// <summary>
    /// The name as shown, with the family name capitalized only when <paramref name="capitalizeFamilyName"/> is set.
    /// </summary>
    public string FormatName(bool capitalizeFamilyName)
    {
        string name = PersonName.Format(GivenNames, FamilyName, IsFamilyNameFirst, capitalizeFamilyName);
        return name.Length == 0 ? "Unnamed" : name;
    }

    /// <summary>
    /// Gets the initials, in the same order as <see cref="DisplayName"/>.
    /// </summary>
    public string Initials
    {
        get
        {
            string leading = IsFamilyNameFirst ? FamilyName : GivenNames;
            string trailing = IsFamilyNameFirst ? GivenNames : FamilyName;
            char first = leading.FirstOrDefault(char.IsLetter);
            char second = trailing.FirstOrDefault(char.IsLetter);
            if (first == '\0' && second == '\0')
            {
                return "?";
            }

            return $"{CharOrEmpty(first)}{CharOrEmpty(second)}".ToUpperInvariant();
        }
    }

    /// <summary>The birth year, or the birth and death years. Empty when neither date is known. Months and days are left out.</summary>
    public string Lifespan
    {
        get
        {
            if (BirthDate is null && DeathDate is null)
            {
                return string.Empty;
            }

            string birth = BirthDate?.Year.ToString() ?? string.Empty;
            return DeathDate is null ? birth : $"{birth} – {DeathDate.Value.Year}";
        }
    }

    private static string CharOrEmpty(char value) => value == '\0' ? string.Empty : value.ToString();
}
