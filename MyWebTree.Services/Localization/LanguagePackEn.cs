using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>English text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackEn : ILanguagePack
{
    /// <summary>The English strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "en";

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