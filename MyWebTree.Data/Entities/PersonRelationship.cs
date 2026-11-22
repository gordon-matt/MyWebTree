namespace MyWebTree.Data.Entities;

/// <summary>
/// A link between two people in one tree. New rows are spouse links, stored once from the lower person id to the higher one.
/// A parent value is only found in a database that has not been migrated to parent sets.
/// </summary>
public class PersonRelationship : BaseEntity<int>
{
    /// <summary>The tree both people belong to.</summary>
    public int TreeId { get; set; }

    /// <summary>The person the link starts from. For a spouse this is the lower id.</summary>
    public int FromPersonId { get; set; }

    /// <summary>The person the link points to. For a spouse this is the higher id.</summary>
    public int ToPersonId { get; set; }

    /// <summary>Spouse for a new row. Parent only remains from a database that has not been migrated.</summary>
    public RelationshipKind Kind { get; set; }

    /// <summary>The person <see cref="FromPersonId"/> points at.</summary>
    public virtual Person? FromPerson { get; set; }

    /// <summary>The person <see cref="ToPersonId"/> points at.</summary>
    public virtual Person? ToPerson { get; set; }
}

/// <summary>The spouse-link table. Deleting a person is restricted while a link still points at them.</summary>
public class PersonRelationshipMap : IEntityTypeConfiguration<PersonRelationship>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PersonRelationship> builder)
    {
        builder.ToTable(Constants.Tables.Relationships, Constants.Schema);
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Kind).HasConversion<int>();

        builder.HasOne(m => m.FromPerson)
            .WithMany()
            .HasForeignKey(m => m.FromPersonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.ToPerson)
            .WithMany()
            .HasForeignKey(m => m.ToPersonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => new { m.TreeId, m.Kind });
        builder.HasIndex(m => new { m.FromPersonId, m.ToPersonId, m.Kind }).IsUnique();
    }
}
