using Localize;

namespace MyWebTree.Localization;

/// <summary>Russian text for kinship labels and family-rule messages.</summary>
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
        [MyWebTreeCoreStrings.Kinship.Husband] = "Муж",
        [MyWebTreeCoreStrings.Kinship.Wife] = "Жена",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "Супруг",
        [MyWebTreeCoreStrings.Kinship.Father] = "Отец",
        [MyWebTreeCoreStrings.Kinship.Mother] = "Мать",
        [MyWebTreeCoreStrings.Kinship.Parent] = "Родитель",
        [MyWebTreeCoreStrings.Kinship.Son] = "Сын",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "Дочь",
        [MyWebTreeCoreStrings.Kinship.Child] = "Ребёнок",
        [MyWebTreeCoreStrings.Kinship.Brother] = "Брат",
        [MyWebTreeCoreStrings.Kinship.Sister] = "Сестра",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "Брат или сестра",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "Дедушка",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "Бабушка",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "Дедушка или бабушка",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "Внук",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "Внучка",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "Внук или внучка",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "Дядя",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "Тётя",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "Тётя или дядя",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "Племянник",
        [MyWebTreeCoreStrings.Kinship.Niece] = "Племянница",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "Племянник или племянница",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "Двоюродный брат или сестра",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "Зять",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "Невестка",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "Зять или невестка",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "Свёкор или тесть",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "Свекровь или тёща",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "Родитель супруга",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "Шурин или деверь",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "Золовка или свояченица",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "Свойственник",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "Этого человека больше нет в дереве.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "Эти двое уже супруги.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "Выберите, какого родственника добавить.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "Человека нельзя связать с самим собой.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "Выберите, какую связь создать.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "Эти двое не связаны.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "Набору родителей нужны один или два человека.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} указывает одного и того же родителя дважды.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "У {0} уже есть родные родители.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "У {0} уже есть этот набор родителей.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "Этого набора родителей больше нет.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "Эти двое уже родитель и ребёнок.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "У {0} уже есть двое родителей.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "У {0} уже есть двое родителей в этой семье.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "У {0} уже есть отец.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "У {0} уже есть мать.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} не может быть родственником самому себе.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "У {0} два набора родителей с одним и тем же id.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "У {0} больше двух родителей.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "У {0} один и тот же набор родителей указан больше одного раза.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "Родители {0} датированы раньше рождения.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "Связи родитель–ребёнок должны идти в обе стороны.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "Брак должен быть записан для обоих людей.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} не может одновременно быть в браке с человеком и происходить от него.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "Тогда {0} стал бы собственным предком.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "Смерть {0} датирована раньше рождения.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "Эти двое не связаны в этом наборе родителей.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} является родителем {1} больше чем в одном наборе. Выберите, какую связь снять.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} родился раньше {1}.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} умер раньше, чем родился {1}.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "Другого родителя больше нет в дереве.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "Другой родитель должен быть супругом.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "Дайте этому человеку имя.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "Имена могут содержать не больше {0} символов.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "Смерть нельзя датировать раньше рождения.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "Место рождения слишком длинное.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "Место смерти слишком длинное.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "Адрес изображения слишком длинный.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "Заметки слишком длинные.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "Этого больше нет. Возможно, это удалили.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "У вас нет прав на это действие.",
        [MyWebTreeCoreStrings.Display.SignIn] = "Войдите, чтобы продолжить.",
        [MyWebTreeCoreStrings.Display.Conflict] = "Это конфликтует с тем, что уже существует.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "Некоторые указанные значения были недопустимы.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "Семейное дерево временно недоступно.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "Что-то пошло не так. Попробуйте ещё раз.",
    };
}