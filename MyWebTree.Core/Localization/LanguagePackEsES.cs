using Localize;

namespace MyWebTree.Localization;

/// <summary>Spanish (Spain) text for kinship labels and family-rule messages.</summary>
[LocalizePack]
public sealed class LanguagePackEsES : ILanguagePack
{
    /// <summary>The Spanish (Spain) strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "es-ES";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeCoreStrings.Kinship.Husband] = "Esposo",
        [MyWebTreeCoreStrings.Kinship.Wife] = "Esposa",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "Cónyuge",
        [MyWebTreeCoreStrings.Kinship.Father] = "Padre",
        [MyWebTreeCoreStrings.Kinship.Mother] = "Madre",
        [MyWebTreeCoreStrings.Kinship.Parent] = "Progenitor",
        [MyWebTreeCoreStrings.Kinship.Son] = "Hijo",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "Hija",
        [MyWebTreeCoreStrings.Kinship.Child] = "Hijo o hija",
        [MyWebTreeCoreStrings.Kinship.Brother] = "Hermano",
        [MyWebTreeCoreStrings.Kinship.Sister] = "Hermana",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "Hermano o hermana",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "Abuelo",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "Abuela",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "Abuelo o abuela",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "Nieto",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "Nieta",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "Nieto o nieta",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "Tío",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "Tía",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "Tío o tía",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "Sobrino",
        [MyWebTreeCoreStrings.Kinship.Niece] = "Sobrina",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "Sobrino o sobrina",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "Primo",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "Yerno",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "Nuera",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "Yerno o nuera",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "Suegro",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "Suegra",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "Suegro o suegra",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "Cuñado",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "Cuñada",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "Cuñado o cuñada",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "Esa persona ya no está en el árbol.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "Esas dos personas ya son cónyuges.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "Elija qué familiar añadir.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "Una persona no puede vincularse consigo misma.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "Elija qué vínculo crear.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "Esas dos personas no están vinculadas.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "Un conjunto de padres necesita una o dos personas.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} indica el mismo progenitor dos veces.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} ya tiene padres de nacimiento.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} ya tiene ese conjunto de padres.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "Ese conjunto de padres ya no está.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "Esas dos personas ya son progenitor e hijo.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} ya tiene dos padres.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} ya tiene dos padres en esa familia.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} ya tiene un padre.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} ya tiene una madre.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} no puede estar emparentado consigo mismo.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} tiene dos conjuntos de padres con el mismo id.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} tiene más de dos padres.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} tiene el mismo conjunto de padres más de una vez.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "Los padres de {0} están fechados antes de su nacimiento.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "Los vínculos de padre e hijo deben ir en ambos sentidos.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "Un matrimonio debe registrarse para las dos personas.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} no puede estar casado con una persona y descender de ella a la vez.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "Eso haría que {0} fuera su propio antepasado.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "La muerte de {0} está fechada antes de su nacimiento.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "Esas dos personas no están vinculadas en ese conjunto de padres.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} es progenitor de {1} en más de un conjunto. Elija cuál desvincular.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} nació antes que {1}.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} murió antes de que naciera {1}.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "El otro progenitor ya no está en el árbol.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "El otro progenitor tiene que ser un cónyuge.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "Dé un nombre a esta persona.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "Los nombres pueden tener como máximo {0} caracteres.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "La muerte no puede fecharse antes del nacimiento.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "El lugar de nacimiento es demasiado largo.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "El lugar de muerte es demasiado largo.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "La dirección de la imagen es demasiado larga.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "Las notas son demasiado largas.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "Eso ya no existe. Puede que se haya eliminado.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "No tiene permiso para hacer eso.",
        [MyWebTreeCoreStrings.Display.SignIn] = "Inicie sesión para continuar.",
        [MyWebTreeCoreStrings.Display.Conflict] = "Eso entra en conflicto con algo que ya existe.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "Algunos de los valores indicados no eran válidos.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "El árbol familiar no está disponible temporalmente.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "Algo salió mal. Inténtelo de nuevo.",
    };
}