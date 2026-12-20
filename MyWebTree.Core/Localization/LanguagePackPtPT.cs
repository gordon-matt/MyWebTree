using Localize;

namespace MyWebTree.Localization;

/// <summary>Portuguese (Portugal) text for kinship labels and family-rule messages.</summary>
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
        [MyWebTreeCoreStrings.Kinship.Husband] = "Marido",
        [MyWebTreeCoreStrings.Kinship.Wife] = "Esposa",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "Cônjuge",
        [MyWebTreeCoreStrings.Kinship.Father] = "Pai",
        [MyWebTreeCoreStrings.Kinship.Mother] = "Mãe",
        [MyWebTreeCoreStrings.Kinship.Parent] = "Progenitor",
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
        [MyWebTreeCoreStrings.Rules.PersonGone] = "Essa pessoa já não está na árvore.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "Essas duas pessoas já são cônjuges.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "Escolha que familiar adicionar.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "Uma pessoa não pode ser ligada a si própria.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "Escolha que ligação criar.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "Essas duas pessoas não estão ligadas.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "Um conjunto de pais precisa de uma ou duas pessoas.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} indica o mesmo progenitor duas vezes.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} já tem pais de nascimento.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} já tem esse conjunto de pais.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "Esse conjunto de pais já não está lá.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "Essas duas pessoas já são progenitor e filho.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} já tem dois pais.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} já tem dois pais nessa família.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} já tem um pai.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} já tem uma mãe.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} não pode estar aparentado consigo próprio.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} tem dois conjuntos de pais com o mesmo id.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} tem mais de dois pais.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} tem o mesmo conjunto de pais mais do que uma vez.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "Os pais de {0} estão datados antes do nascimento.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "As ligações de pai e filho têm de apontar nos dois sentidos.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "Um casamento tem de ser registado para as duas pessoas.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} não pode estar casado com uma pessoa e descender dela ao mesmo tempo.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "Isso faria de {0} o seu próprio antepassado.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "A morte de {0} está datada antes do nascimento.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "Essas duas pessoas não estão ligadas nesse conjunto de pais.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} é progenitor de {1} em mais do que um conjunto. Escolha qual desligar.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} nasceu antes de {1}.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} morreu antes de {1} nascer.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "O outro progenitor já não está na árvore.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "O outro progenitor tem de ser um cônjuge.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "Dê um nome a esta pessoa.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "Os nomes podem ter no máximo {0} caracteres.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "A morte não pode ser datada antes do nascimento.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "O local de nascimento é demasiado longo.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "O local de morte é demasiado longo.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "O endereço da imagem é demasiado longo.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "As notas são demasiado longas.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "Isso já não existe. Pode ter sido eliminado.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "Não tem permissão para fazer isso.",
        [MyWebTreeCoreStrings.Display.SignIn] = "Inicie sessão para continuar.",
        [MyWebTreeCoreStrings.Display.Conflict] = "Isso entra em conflito com algo que já existe.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "Alguns dos valores indicados não eram válidos.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "A árvore genealógica está temporariamente indisponível.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "Algo correu mal. Tente novamente.",
    };
}