using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>French (Canada) text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackFrCA : ILanguagePack
{
    /// <summary>The French (Canada) strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "fr-CA";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "Cet arbre généalogique n'existe plus.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "La description est trop longue.",
        [MyWebTreeServicesStrings.DuplicateIds] = "Deux personnes ont reçu le même id.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Veuillez donner un nom à l'arbre.",
        [MyWebTreeServicesStrings.NameTooLong] = "Ce nom est trop long.",
    };
}