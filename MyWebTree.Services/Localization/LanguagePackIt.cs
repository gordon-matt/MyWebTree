using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Italian text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackIt : ILanguagePack
{
    /// <summary>The Italian strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "it";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "Quell'albero genealogico non esiste più.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "La descrizione è troppo lunga.",
        [MyWebTreeServicesStrings.DuplicateIds] = "Due persone hanno ricevuto lo stesso id.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Dai un nome all'albero.",
        [MyWebTreeServicesStrings.NameTooLong] = "Quel nome è troppo lungo.",
    };
}