using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Portuguese (Portugal) text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackPtPT : ILanguagePack
{
    /// <summary>The Portuguese (Portugal) strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "pt-PT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "Essa árvore genealógica já não existe.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "A descrição é demasiado longa.",
        [MyWebTreeServicesStrings.DuplicateIds] = "Duas pessoas receberam o mesmo id.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Dê um nome à árvore.",
        [MyWebTreeServicesStrings.NameTooLong] = "Esse nome é demasiado longo.",
    };
}