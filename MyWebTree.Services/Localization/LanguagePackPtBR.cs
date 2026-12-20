using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Portuguese (Brazil) text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackPtBR : ILanguagePack
{
    /// <summary>The Portuguese (Brazil) strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "pt-BR";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "Essa árvore genealógica não existe mais.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "A descrição é longa demais.",
        [MyWebTreeServicesStrings.DuplicateIds] = "Duas pessoas receberam o mesmo id.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Dê um nome à árvore.",
        [MyWebTreeServicesStrings.NameTooLong] = "Esse nome é longo demais.",
    };
}