using Localize;

namespace MyWebTree.Localization;

/// <summary>Austrian German text for kinship labels and family-rule messages.</summary>
[LocalizePack]
public sealed class LanguagePackDeAT : ILanguagePack
{
    /// <summary>The Austrian German strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "de-AT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeCoreStrings.Kinship.Husband] = "Ehemann",
        [MyWebTreeCoreStrings.Kinship.Wife] = "Ehefrau",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "Ehepartner",
        [MyWebTreeCoreStrings.Kinship.Father] = "Vater",
        [MyWebTreeCoreStrings.Kinship.Mother] = "Mutter",
        [MyWebTreeCoreStrings.Kinship.Parent] = "Elternteil",
        [MyWebTreeCoreStrings.Kinship.Son] = "Sohn",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "Tochter",
        [MyWebTreeCoreStrings.Kinship.Child] = "Kind",
        [MyWebTreeCoreStrings.Kinship.Brother] = "Bruder",
        [MyWebTreeCoreStrings.Kinship.Sister] = "Schwester",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "Geschwister",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "Großvater",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "Großmutter",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "Großelternteil",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "Enkel",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "Enkelin",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "Enkelkind",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "Onkel",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "Tante",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "Tante oder Onkel",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "Neffe",
        [MyWebTreeCoreStrings.Kinship.Niece] = "Nichte",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "Nichte oder Neffe",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "Cousin oder Cousine",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "Schwiegersohn",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "Schwiegertochter",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "Schwiegerkind",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "Schwiegervater",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "Schwiegermutter",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "Schwiegerelternteil",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "Schwager",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "Schwägerin",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "Schwager oder Schwägerin",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "Diese Person ist nicht mehr im Baum.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "Die beiden sind bereits Ehepartner.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "Wählen Sie, welche verwandte Person hinzugefügt werden soll.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "Eine Person kann nicht mit sich selbst verknüpft werden.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "Wählen Sie, welche Verknüpfung erstellt werden soll.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "Die beiden sind nicht verknüpft.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "Eine Elterngruppe braucht eine oder zwei Personen.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} nennt denselben Elternteil zweimal.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} hat bereits leibliche Eltern.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} hat diese Elterngruppe bereits.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "Diese Elterngruppe ist nicht mehr vorhanden.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "Die beiden sind bereits Elternteil und Kind.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} hat bereits zwei Elternteile.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} hat in dieser Familie bereits zwei Elternteile.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} hat bereits einen Vater.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} hat bereits eine Mutter.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} kann nicht mit sich selbst verwandt sein.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} hat zwei Elterngruppen mit derselben id.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} hat mehr als zwei Elternteile.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} hat dieselbe Elterngruppe mehr als einmal.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "Die Eltern von {0} sind vor der Geburt datiert.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "Eltern-Kind-Verknüpfungen müssen in beide Richtungen zeigen.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "Eine Ehe muss für beide Personen eingetragen sein.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} kann nicht zugleich mit derselben Person verheiratet und von ihr abstammen.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "Damit wäre {0} der eigene Vorfahr.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "Der Tod von {0} ist vor der Geburt datiert.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "Die beiden sind in dieser Elterngruppe nicht verknüpft.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} ist in mehr als einer Gruppe Elternteil von {1}. Wählen Sie, welche Verknüpfung gelöst werden soll.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} wurde vor {1} geboren.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} starb, bevor {1} geboren wurde.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "Der andere Elternteil ist nicht mehr im Baum.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "Der andere Elternteil muss ein Ehepartner sein.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "Geben Sie dieser Person einen Namen.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "Namen dürfen höchstens {0} Zeichen lang sein.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "Der Tod kann nicht vor der Geburt datiert sein.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "Der Geburtsort ist zu lang.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "Der Sterbeort ist zu lang.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "Die Bildadresse ist zu lang.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "Die Notizen sind zu lang.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "Das gibt es nicht mehr. Es wurde vielleicht gelöscht.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "Dazu fehlt Ihnen die Berechtigung.",
        [MyWebTreeCoreStrings.Display.SignIn] = "Bitte melden Sie sich an, um fortzufahren.",
        [MyWebTreeCoreStrings.Display.Conflict] = "Das steht im Widerspruch zu etwas, das bereits existiert.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "Einige der angegebenen Werte waren ungültig.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "Der Stammbaum ist vorübergehend nicht verfügbar.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "Etwas ist schiefgelaufen. Bitte versuchen Sie es noch einmal.",
    };
}