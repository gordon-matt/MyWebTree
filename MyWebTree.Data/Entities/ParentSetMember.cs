using System.Diagnostics;

namespace MyWebTree.Data.Entities;

/// <summary>
/// One parent in a <see cref="ParentSet"/>.
/// </summary>
[DebuggerDisplay("{ParentSetId} {ParentPersonId}")]
public class ParentSetMember : BaseEntity<int>
{
    /// <summary>
    /// Gets or sets the tree identifier. It repeats the set's tree so a whole tree can be cleared without a join.
    /// </summary>
    public int TreeId { get; set; }

    /// <summary>
    /// Gets or sets the set this parent belongs to.
    /// </summary>
    public int ParentSetId { get; set; }

    /// <summary>The person who is a parent in this set.</summary>
    public int ParentPersonId { get; set; }

    /// <summary>The set <see cref="ParentSetId"/> points at. Deleting the set deletes this row.</summary>
    public virtual ParentSet? ParentSet { get; set; }

    /// <summary>The person <see cref="ParentPersonId"/> points at. The row is removed before the person is.</summary>
    public virtual Person? ParentPerson { get; set; }
}

/// <summary>One parent of one set. The set cascades; the person does not.</summary>
public class ParentSetMemberMap : IEntityTypeConfiguration<ParentSetMember>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ParentSetMember> builder)
    {
        builder.ToTable(Constants.Tables.ParentSetMembers, Constants.Schema);
        builder.HasKey(m => m.Id);

        builder.HasOne(m => m.ParentSet)
            .WithMany(m => m.Members)
            .HasForeignKey(m => m.ParentSetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(m => m.ParentPerson)
            .WithMany()
            .HasForeignKey(m => m.ParentPersonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => m.TreeId);
        builder.HasIndex(m => m.ParentPersonId);
        builder.HasIndex(m => new { m.ParentSetId, m.ParentPersonId }).IsUnique();
    }
}
