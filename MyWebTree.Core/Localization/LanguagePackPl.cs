using Localize;

namespace MyWebTree.Localization;

/// <summary>Polish text for kinship labels and family-rule messages.</summary>
[LocalizePack]
public sealed class LanguagePackPl : ILanguagePack
{
    /// <summary>The Polish strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "pl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeCoreStrings.Kinship.Husband] = "Mąż",
        [MyWebTreeCoreStrings.Kinship.Wife] = "Żona",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "Małżonek",
        [MyWebTreeCoreStrings.Kinship.Father] = "Ojciec",
        [MyWebTreeCoreStrings.Kinship.Mother] = "Matka",
        [MyWebTreeCoreStrings.Kinship.Parent] = "Rodzic",
        [MyWebTreeCoreStrings.Kinship.Son] = "Syn",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "Córka",
        [MyWebTreeCoreStrings.Kinship.Child] = "Dziecko",
        [MyWebTreeCoreStrings.Kinship.Brother] = "Brat",
        [MyWebTreeCoreStrings.Kinship.Sister] = "Siostra",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "Brat lub siostra",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "Dziadek",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "Babcia",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "Dziadek lub babcia",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "Wnuk",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "Wnuczka",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "Wnuk lub wnuczka",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "Wuj",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "Ciotka",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "Ciotka lub wuj",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "Bratanek",
        [MyWebTreeCoreStrings.Kinship.Niece] = "Bratanica",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "Bratanek lub bratanica",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "Kuzyn",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "Zięć",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "Synowa",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "Zięć lub synowa",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "Teść",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "Teściowa",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "Teść lub teściowa",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "Szwagier",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "Szwagierka",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "Szwagier lub szwagierka",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "Tej osoby nie ma już w drzewie.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "Te dwie osoby są już małżonkami.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "Wybierz, którego krewnego dodać.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "Osoby nie można połączyć z samą sobą.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "Wybierz, które połączenie utworzyć.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "Te dwie osoby nie są połączone.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "Zestaw rodziców potrzebuje jednej lub dwóch osób.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} wymienia tego samego rodzica dwa razy.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} ma już rodziców biologicznych.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} ma już ten zestaw rodziców.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "Tego zestawu rodziców już nie ma.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "Te dwie osoby są już rodzicem i dzieckiem.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} ma już dwoje rodziców.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} ma już dwoje rodziców w tej rodzinie.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} ma już ojca.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} ma już matkę.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} nie może być spokrewniony z samym sobą.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} ma dwa zestawy rodziców o tym samym id.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} ma więcej niż dwoje rodziców.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} ma ten sam zestaw rodziców więcej niż raz.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "Rodzice osoby {0} są datowani przed jej urodzeniem.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "Połączenia rodzic–dziecko muszą wskazywać w obie strony.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "Małżeństwo musi być zapisane dla obu osób.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} nie może jednocześnie być małżonkiem tej samej osoby i od niej pochodzić.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "To uczyniłoby {0} własnym przodkiem.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "Śmierć osoby {0} jest datowana przed jej urodzeniem.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "Te dwie osoby nie są połączone w tym zestawie rodziców.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} jest rodzicem {1} w więcej niż jednym zestawie. Wybierz, które połączenie usunąć.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} urodził się przed {1}.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} zmarł, zanim urodził się {1}.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "Drugiego rodzica nie ma już w drzewie.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "Drugi rodzic musi być małżonkiem.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "Nadaj tej osobie imię.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "Imiona mogą mieć najwyżej {0} znaków.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "Śmierć nie może być datowana przed urodzeniem.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "Miejsce urodzenia jest za długie.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "Miejsce śmierci jest za długie.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "Adres obrazu jest za długi.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "Notatki są za długie.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "Tego już nie ma. Mogło zostać usunięte.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "Nie masz uprawnień, aby to zrobić.",
        [MyWebTreeCoreStrings.Display.SignIn] = "Zaloguj się, aby kontynuować.",
        [MyWebTreeCoreStrings.Display.Conflict] = "To koliduje z czymś, co już istnieje.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "Niektóre podane wartości były nieprawidłowe.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "Drzewo genealogiczne jest tymczasowo niedostępne.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "Coś poszło nie tak. Spróbuj ponownie.",
    };
}