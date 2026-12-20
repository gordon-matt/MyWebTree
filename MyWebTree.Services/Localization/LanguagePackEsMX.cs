using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Spanish (Mexico) text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackEsMX : ILanguagePack
{
    /// <summary>The Spanish (Mexico) strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "es-MX";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "Ese árbol familiar ya no existe.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "La descripción es demasiado larga.",
        [MyWebTreeServicesStrings.DuplicateIds] = "Dos personas recibieron el mismo id.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Ponle un nombre al árbol.",
        [MyWebTreeServicesStrings.NameTooLong] = "Ese nombre es demasiado largo.",
    };
}