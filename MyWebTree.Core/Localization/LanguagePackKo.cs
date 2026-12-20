using Localize;

namespace MyWebTree.Localization;

/// <summary>Korean text for kinship labels and family-rule messages.</summary>
[LocalizePack]
public sealed class LanguagePackKo : ILanguagePack
{
    /// <summary>The Korean strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ko";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeCoreStrings.Kinship.Husband] = "남편",
        [MyWebTreeCoreStrings.Kinship.Wife] = "아내",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "배우자",
        [MyWebTreeCoreStrings.Kinship.Father] = "아버지",
        [MyWebTreeCoreStrings.Kinship.Mother] = "어머니",
        [MyWebTreeCoreStrings.Kinship.Parent] = "부모",
        [MyWebTreeCoreStrings.Kinship.Son] = "아들",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "딸",
        [MyWebTreeCoreStrings.Kinship.Child] = "자녀",
        [MyWebTreeCoreStrings.Kinship.Brother] = "형제",
        [MyWebTreeCoreStrings.Kinship.Sister] = "자매",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "형제자매",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "할아버지",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "할머니",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "조부모",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "손자",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "손녀",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "손주",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "삼촌 또는 외삼촌",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "고모 또는 이모",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "삼촌, 고모, 외삼촌 또는 이모",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "조카",
        [MyWebTreeCoreStrings.Kinship.Niece] = "조카딸",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "조카 또는 조카딸",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "사촌",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "사위",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "며느리",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "사위 또는 며느리",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "시아버지 또는 장인",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "시어머니 또는 장모",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "배우자의 부모",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "시아주버니 또는 처남",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "시누이 또는 처제",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "배우자의 형제자매",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "그 사람은 더 이상 나무에 없습니다.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "그 둘은 이미 배우자입니다.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "추가할 친척을 고르세요.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "자기 자신과는 연결할 수 없습니다.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "만들 연결을 고르세요.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "그 둘은 연결되어 있지 않습니다.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "부모 묶음에는 한 명 또는 두 명이 필요합니다.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0}이(가) 같은 부모를 두 번 적었습니다.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0}에게 이미 친부모가 있습니다.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0}에게 이미 그 부모 묶음이 있습니다.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "그 부모 묶음은 더 이상 없습니다.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "그 둘은 이미 부모와 자녀입니다.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0}에게 이미 부모가 두 명 있습니다.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0}에게 그 가족에서 이미 부모가 두 명 있습니다.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0}에게 이미 아버지가 있습니다.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0}에게 이미 어머니가 있습니다.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0}은(는) 자기 자신의 친척이 될 수 없습니다.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0}에게 같은 id의 부모 묶음이 두 개 있습니다.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0}에게 부모가 두 명보다 많습니다.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0}에게 같은 부모 묶음이 한 번보다 많습니다.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "{0}의 부모가 출생보다 앞선 날짜입니다.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "부모와 자녀 연결은 양쪽을 가리켜야 합니다.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "혼인은 두 사람 모두에 기록되어야 합니다.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0}은(는) 같은 사람과 혼인하면서 그 사람의 자손일 수 없습니다.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "그러면 {0}이(가) 자기 자신의 조상이 됩니다.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "{0}의 사망이 출생보다 앞선 날짜입니다.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "그 둘은 그 부모 묶음에서 연결되어 있지 않습니다.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0}이(가) 둘 이상의 묶음에서 {1}의 부모입니다. 어느 연결을 끊을지 고르세요.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0}이(가) {1}보다 먼저 태어났습니다.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0}이(가) {1}이(가) 태어나기 전에 사망했습니다.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "다른 부모는 더 이상 나무에 없습니다.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "다른 부모는 배우자여야 합니다.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "이 사람에게 이름을 지어 주세요.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "이름은 최대 {0}자입니다.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "사망은 출생보다 앞설 수 없습니다.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "출생지가 너무 깁니다.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "사망지가 너무 깁니다.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "사진 주소가 너무 깁니다.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "메모가 너무 깁니다.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "그것은 더 이상 없습니다. 삭제되었을 수 있습니다.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "그 일을 할 권한이 없습니다.",
        [MyWebTreeCoreStrings.Display.SignIn] = "계속하려면 로그인하세요.",
        [MyWebTreeCoreStrings.Display.Conflict] = "이미 있는 것과 충돌합니다.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "입력한 값 가운데 일부가 올바르지 않았습니다.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "가족 나무를 잠시 사용할 수 없습니다.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "문제가 생겼습니다. 다시 시도하세요.",
    };
}