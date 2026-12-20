using Localize;

namespace MyWebTree.Services.Localization;

/// <summary>Russian text for stored-tree messages.</summary>
[LocalizePack]
public sealed class LanguagePackRu : ILanguagePack
{
    /// <summary>The Russian strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ru";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeServicesStrings.TreeGone] = "Этого семейного дерева больше нет.",
        [MyWebTreeServicesStrings.DescriptionTooLong] = "Описание слишком длинное.",
        [MyWebTreeServicesStrings.DuplicateIds] = "Двум людям дали один и тот же id.",
        [MyWebTreeServicesStrings.GiveTreeAName] = "Дайте дереву имя.",
        [MyWebTreeServicesStrings.NameTooLong] = "Это имя слишком длинное.",
    };
}