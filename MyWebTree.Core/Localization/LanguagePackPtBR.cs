using Localize;

namespace MyWebTree.Localization;

/// <summary>Portuguese (Brazil) text for kinship labels and family-rule messages.</summary>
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
        [MyWebTreeCoreStrings.Kinship.Husband] = "Marido",
        [MyWebTreeCoreStrings.Kinship.Wife] = "Esposa",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "Cônjuge",
        [MyWebTreeCoreStrings.Kinship.Father] = "Pai",
        [MyWebTreeCoreStrings.Kinship.Mother] = "Mãe",
        [MyWebTreeCoreStrings.Kinship.Parent] = "Genitor",
        [MyWebTreeCoreStrings.Kinship.Son] = "Filho",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "Filha",
        [MyWebTreeCoreStrings.Kinship.Child] = "Filho ou filha",
        [MyWebTreeCoreStrings.Kinship.Brother] = "Irmão",
        [MyWebTreeCoreStrings.Kinship.Sister] = "Irmã",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "Irmão ou irmã",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "Avô",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "Avó",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "Avô ou avó",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "Neto",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "Neta",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "Neto ou neta",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "Tio",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "Tia",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "Tio ou tia",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "Sobrinho",
        [MyWebTreeCoreStrings.Kinship.Niece] = "Sobrinha",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "Sobrinho ou sobrinha",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "Primo",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "Genro",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "Nora",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "Genro ou nora",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "Sogro",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "Sogra",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "Sogro ou sogra",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "Cunhado",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "Cunhada",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "Cunhado ou cunhada",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "Essa pessoa não está mais na árvore.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "Essas duas pessoas já são cônjuges.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "Escolha qual parente adicionar.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "Uma pessoa não pode ser vinculada a si mesma.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "Escolha qual vínculo criar.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "Essas duas pessoas não estão vinculadas.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "Um conjunto de pais precisa de uma ou duas pessoas.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} lista o mesmo genitor duas vezes.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} já tem pais de nascimento.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} já tem esse conjunto de pais.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "Esse conjunto de pais não está mais lá.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "Essas duas pessoas já são genitor e filho.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} já tem dois pais.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} já tem dois pais nessa família.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} já tem um pai.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} já tem uma mãe.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} não pode ser parente de si mesmo.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} tem dois conjuntos de pais com o mesmo id.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} tem mais de dois pais.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} tem o mesmo conjunto de pais mais de uma vez.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "Os pais de {0} estão datados antes do nascimento.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "Os vínculos de pai e filho precisam apontar nos dois sentidos.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "Um casamento precisa ser registrado para as duas pessoas.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} não pode ser casado com uma pessoa e descender dela ao mesmo tempo.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "Isso faria de {0} o próprio ancestral.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "A morte de {0} está datada antes do nascimento.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "Essas duas pessoas não estão vinculadas nesse conjunto de pais.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} é genitor de {1} em mais de um conjunto. Escolha qual desvincular.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} nasceu antes de {1}.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} morreu antes de {1} nascer.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "O outro genitor não está mais na árvore.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "O outro genitor precisa ser um cônjuge.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "Dê um nome a esta pessoa.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "Os nomes podem ter no máximo {0} caracteres.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "A morte não pode ser datada antes do nascimento.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "O local de nascimento é longo demais.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "O local de morte é longo demais.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "O endereço da imagem é longo demais.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "As notas são longas demais.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "Isso não existe mais. Pode ter sido excluído.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "Você não tem permissão para fazer isso.",
        [MyWebTreeCoreStrings.Display.SignIn] = "Entre para continuar.",
        [MyWebTreeCoreStrings.Display.Conflict] = "Isso entra em conflito com algo que já existe.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "Alguns dos valores informados não eram válidos.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "A árvore genealógica está temporariamente indisponível.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "Algo deu errado. Tente de novo.",
    };
}