using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>
/// English text shipped with MyWebTree.Services. The culture is invariant, so it is the fallback
/// when a request culture has no translation.
/// </summary>
[LocalizePack]
public sealed class LanguagePackInvariant : ILanguagePack
{
    /// <summary>The invariant strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "That family tree no longer exists.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "The description is too long.",
        [MyWebTreeServicesStrings.DuplicateIds] = "Two people were given the same id.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Give the tree a name.",
        [MyWebTreeServicesStrings.NameTooLong] = "That name is too long.",
    };
}
