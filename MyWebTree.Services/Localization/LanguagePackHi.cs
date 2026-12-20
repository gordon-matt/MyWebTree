using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Hindi text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackHi : ILanguagePack
{
    /// <summary>The Hindi strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "hi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "वह परिवार वृक्ष अब मौजूद नहीं है।",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "विवरण बहुत लंबा है।",
        [MyWebTreeServicesStrings.DuplicateIds] = "दो व्यक्तियों को एक ही id दी गई।",
        [MyWebTreeServicesStrings.GiveTreeAName] = "वृक्ष को एक नाम दें।",
        [MyWebTreeServicesStrings.NameTooLong] = "वह नाम बहुत लंबा है।",
    };
}