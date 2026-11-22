using System.Diagnostics;

namespace MyWebTree.Data.Entities;

/// <summary>One stored family. Its people, spouse links, and parent sets are separate rows.</summary>
[DebuggerDisplay("{Name}")]
public class FamilyTree : BaseEntity<int>
{
    /// <summary>The name shown in the tree list. At most 120 characters.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Optional text. At most 500 characters.</summary>
    public string? Description { get; set; }

    /// <summary>Who the chart is centered on, or <see langword="null"/>. Deleting that person clears this.</summary>
    public int? FocusPersonId { get; set; }

    /// <summary>When the tree was created, in UTC.</summary>
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>When the tree was last saved, in UTC.</summary>
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>The person <see cref="FocusPersonId"/> points at.</summary>
    public virtual Person? FocusPerson { get; set; }

    /// <summary>Every person in this tree.</summary>
    public virtual ICollection<Person> People { get; set; } = [];
}

/// <summary>Column lengths, UTC timestamps, and the optional focus person for <see cref="FamilyTree"/>.</summary>
public class FamilyTreeMap : IEntityTypeConfiguration<FamilyTree>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<FamilyTree> builder)
    {
        builder.ToTable(Constants.Tables.Trees, Constants.Schema);
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Name).IsRequired().HasMaxLength(Constants.MaxLengths.TreeName).IsUnicode(true);
        builder.Property(m => m.Description).HasMaxLength(Constants.MaxLengths.Description).IsUnicode(true);
        builder.Property(m => m.CreatedAtUtc).HasConversion(UtcDateTimeConverter.Instance);
        builder.Property(m => m.UpdatedAtUtc).HasConversion(UtcDateTimeConverter.Instance);

        builder.HasOne(m => m.FocusPerson)
            .WithMany()
            .HasForeignKey(m => m.FocusPersonId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
