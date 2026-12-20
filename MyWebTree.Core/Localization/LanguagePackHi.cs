using Localize;

namespace MyWebTree.Localization;

/// <summary>Hindi text for kinship labels and family-rule messages.</summary>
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
        [MyWebTreeCoreStrings.Kinship.Husband] = "पति",
        [MyWebTreeCoreStrings.Kinship.Wife] = "पत्नी",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "जीवनसाथी",
        [MyWebTreeCoreStrings.Kinship.Father] = "पिता",
        [MyWebTreeCoreStrings.Kinship.Mother] = "माता",
        [MyWebTreeCoreStrings.Kinship.Parent] = "अभिभावक",
        [MyWebTreeCoreStrings.Kinship.Son] = "पुत्र",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "पुत्री",
        [MyWebTreeCoreStrings.Kinship.Child] = "संतान",
        [MyWebTreeCoreStrings.Kinship.Brother] = "भाई",
        [MyWebTreeCoreStrings.Kinship.Sister] = "बहन",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "भाई या बहन",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "दादा या नाना",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "दादी या नानी",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "दादा-दादी या नाना-नानी",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "पोता या नाती",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "पोती या नातिन",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "पोता-पोती या नाती-नातिन",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "चाचा या मामा",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "चाची या मामी",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "चाचा-चाची या मामा-मामी",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "भतीजा या भांजा",
        [MyWebTreeCoreStrings.Kinship.Niece] = "भतीजी या भांजी",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "भतीजा-भतीजी या भांजा-भांजी",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "चचेरा या ममेरा भाई-बहन",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "दामाद",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "बहू",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "दामाद या बहू",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "ससुर",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "सास",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "जीवनसाथी के माता-पिता",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "साला या देवर",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "साली या ननद",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "जीवनसाथी का भाई या बहन",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "वह व्यक्ति अब पेड़ में नहीं है।",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "वे दोनों पहले से जीवनसाथी हैं।",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "चुनें कि किस रिश्तेदार को जोड़ना है।",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "किसी व्यक्ति को स्वयं से नहीं जोड़ा जा सकता।",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "चुनें कि कौन सा संबंध बनाना है।",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "वे दोनों जुड़े नहीं हैं।",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "अभिभावकों के समूह में एक या दो व्यक्ति चाहिए।",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} एक ही अभिभावक को दो बार लिखता है।",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} के पास पहले से जन्म के अभिभावक हैं।",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} के पास पहले से अभिभावकों का वह समूह है।",
        [MyWebTreeCoreStrings.Rules.SetGone] = "अभिभावकों का वह समूह अब नहीं है।",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "वे दोनों पहले से अभिभावक और संतान हैं।",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} के पास पहले से दो अभिभावक हैं।",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} के पास उस परिवार में पहले से दो अभिभावक हैं।",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} के पास पहले से पिता हैं।",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} के पास पहले से माता हैं।",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} स्वयं का रिश्तेदार नहीं हो सकता।",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} के पास एक ही id वाले अभिभावकों के दो समूह हैं।",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} के पास दो से अधिक अभिभावक हैं।",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} के पास अभिभावकों का वही समूह एक से अधिक बार है।",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "{0} के अभिभावक जन्म से पहले की तिथि पर हैं।",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "अभिभावक और संतान के संबंध दोनों दिशाओं में होने चाहिए।",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "विवाह दोनों व्यक्तियों के लिए दर्ज होना चाहिए।",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} एक ही व्यक्ति से विवाहित और उसी का वंशज दोनों नहीं हो सकता।",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "इससे {0} स्वयं का पूर्वज बन जाएगा।",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "{0} की मृत्यु जन्म से पहले की तिथि पर है।",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "वे दोनों अभिभावकों के उस समूह में जुड़े नहीं हैं।",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} एक से अधिक समूह में {1} का अभिभावक है। चुनें कि कौन सा संबंध हटाना है।",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} का जन्म {1} से पहले हुआ।",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} की मृत्यु {1} के जन्म से पहले हुई।",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "दूसरा अभिभावक अब पेड़ में नहीं है।",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "दूसरे अभिभावक को जीवनसाथी होना चाहिए।",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "इस व्यक्ति को एक नाम दें।",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "नाम अधिकतम {0} अक्षर के हो सकते हैं।",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "मृत्यु जन्म से पहले की तिथि पर नहीं हो सकती।",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "जन्म स्थान बहुत लंबा है।",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "मृत्यु स्थान बहुत लंबा है।",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "चित्र का पता बहुत लंबा है।",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "टिप्पणियाँ बहुत लंबी हैं।",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "वह अब मौजूद नहीं है। शायद उसे हटा दिया गया।",
        [MyWebTreeCoreStrings.Display.NoPermission] = "आपको यह करने की अनुमति नहीं है।",
        [MyWebTreeCoreStrings.Display.SignIn] = "जारी रखने के लिए साइन इन करें।",
        [MyWebTreeCoreStrings.Display.Conflict] = "यह पहले से मौजूद किसी चीज़ से टकराता है।",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "दिए गए कुछ मान मान्य नहीं थे।",
        [MyWebTreeCoreStrings.Display.Unavailable] = "परिवार वृक्ष अभी उपलब्ध नहीं है।",
        [MyWebTreeCoreStrings.Display.TryAgain] = "कुछ गलत हो गया। कृपया फिर कोशिश करें।",
    };
}