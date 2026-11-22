using MyWebTree.Models;

namespace MyWebTree.Services;

/// <summary>
/// Stores whole family trees. A host that already owns its people uses the component and
/// <c>FamilyGraphEditor</c> and does not call this.
/// </summary>
public interface IFamilyTreeService
{
    /// <summary>Lists every stored tree, ordered by name. The list is empty when there are none.</summary>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The summaries, including how many people each tree has.</returns>
    Task<Result<IReadOnlyList<FamilyTreeSummary>>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets one tree and every person in it. People are ordered by birth date, then family name, then given names.</summary>
    /// <param name="treeId">The tree.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The tree, or not found when it has been deleted.</returns>
    Task<Result<FamilyTreeDetail>> GetAsync(int treeId, CancellationToken cancellationToken = default);

    /// <summary>Creates an empty tree. The name is trimmed. A blank name, or one longer than 120 characters, is invalid. A description longer than 500 characters is invalid.</summary>
    /// <param name="name">The name shown in the list.</param>
    /// <param name="description">Optional text. Blank becomes <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the insert.</param>
    /// <returns>The new tree, with no people.</returns>
    Task<Result<FamilyTreeDetail>> CreateAsync(string name, string? description, CancellationToken cancellationToken = default);

    /// <summary>Changes a tree's name. The same name rules as <see cref="CreateAsync"/> apply.</summary>
    /// <param name="treeId">The tree.</param>
    /// <param name="name">The new name.</param>
    /// <param name="cancellationToken">Cancels the update.</param>
    /// <returns>The renamed tree, or not found when it has been deleted.</returns>
    Task<Result<FamilyTreeDetail>> RenameAsync(int treeId, string name, CancellationToken cancellationToken = default);

    /// <summary>Deletes a tree and every person, spouse link, and parent set in it.</summary>
    /// <param name="treeId">The tree.</param>
    /// <param name="cancellationToken">Cancels the delete.</param>
    /// <returns>Success, or not found when the tree has already been deleted.</returns>
    Task<Result> DeleteAsync(int treeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces the people, spouse links, and parent sets of a tree. Placeholder cards are ignored.
    /// A person whose id is a stored integer is updated. Any other id is inserted and given a new id.
    /// A stored person missing from <paramref name="people"/> is deleted. A parent set keeps its id
    /// while it still belongs to the same stored child. The returned people use those stored ids.
    /// </summary>
    /// <param name="treeId">The tree.</param>
    /// <param name="people">The whole graph. Duplicate ids are invalid, and the graph must pass the family rules.</param>
    /// <param name="focusPersonId">Who the tree is centered on, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>The stored tree. Not found when the tree has been deleted.</returns>
    Task<Result<FamilyTreeDetail>> SaveAsync(
        int treeId,
        IReadOnlyList<PersonData> people,
        string? focusPersonId,
        CancellationToken cancellationToken = default);

    /// <summary>Creates the fictional Ward family, four generations, and centers it on David Ward.</summary>
    /// <param name="cancellationToken">Cancels the create.</param>
    /// <returns>The new tree.</returns>
    Task<Result<FamilyTreeDetail>> CreateSampleAsync(CancellationToken cancellationToken = default);
}
