using System.Diagnostics;
using MyWebTree.Models;

namespace MyWebTree.Data.Entities;

/// <summary>One person in a tree. Relatives are spouse rows and parent sets, not columns on this row.</summary>
[DebuggerDisplay("{GivenNames} {FamilyName}")]
public class Person : BaseEntity<int>
{
    /// <summary>The tree this person belongs to.</summary>
    public int TreeId { get; set; }

    /// <summary>Unknown, male, or female.</summary>
    public Gender Gender { get; set; }

    /// <summary>Given names, as entered. At most 200 characters.</summary>
    public string GivenNames { get; set; } = string.Empty;

    /// <summary>The family name, as entered. At most 200 characters.</summary>
    public string FamilyName { get; set; } = string.Empty;

    /// <summary>
    /// When set, the family name is shown before the given names, as in Nguyen Thanh Ha.
    /// </summary>
    public bool IsFamilyNameFirst { get; set; }

    /// <summary>When the person was born, stored as a year, a year and month, or a full day.</summary>
    public PartialDate? BirthDate { get; set; }

    /// <summary>When the person died, stored the same way as <see cref="BirthDate"/>.</summary>
    public PartialDate? DeathDate { get; set; }

    /// <summary>Where the person was born. At most 200 characters.</summary>
    public string? BirthPlace { get; set; }

    /// <summary>Where the person died. At most 200 characters.</summary>
    public string? DeathPlace { get; set; }

    /// <summary>An image address. At most 500 characters.</summary>
    public string? AvatarUrl { get; set; }

    /// <summary>Free text. At most 4000 characters.</summary>
    public string? Notes { get; set; }

    /// <summary>The tree row. <see cref="TreeId"/> is the foreign key.</summary>
    public virtual FamilyTree? Tree { get; set; }
}

/// <summary>Column lengths and the required tree for <see cref="Person"/>.</summary>
public class PersonMap : IEntityTypeConfiguration<Person>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable(Constants.Tables.People, Constants.Schema);
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Gender).HasConversion<int>();
        builder.Property(m => m.GivenNames).IsRequired().HasMaxLength(Constants.MaxLengths.PersonName).IsUnicode(true);
        builder.Property(m => m.FamilyName).IsRequired().HasMaxLength(Constants.MaxLengths.PersonName).IsUnicode(true);
        builder.Property(m => m.IsFamilyNameFirst).HasDefaultValue(false);
        builder.Property(m => m.BirthDate).HasConversion(PartialDateConverter.Instance).HasMaxLength(10).IsUnicode(false);
        builder.Property(m => m.DeathDate).HasConversion(PartialDateConverter.Instance).HasMaxLength(10).IsUnicode(false);
        builder.Property(m => m.BirthPlace).HasMaxLength(Constants.MaxLengths.Place).IsUnicode(true);
        builder.Property(m => m.DeathPlace).HasMaxLength(Constants.MaxLengths.Place).IsUnicode(true);
        builder.Property(m => m.AvatarUrl).HasMaxLength(Constants.MaxLengths.AvatarUrl).IsUnicode(false);
        builder.Property(m => m.Notes).HasMaxLength(Constants.MaxLengths.Notes).IsUnicode(true);

        builder.HasOne(m => m.Tree)
            .WithMany(m => m.People)
            .HasForeignKey(m => m.TreeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => m.TreeId);
    }
}
