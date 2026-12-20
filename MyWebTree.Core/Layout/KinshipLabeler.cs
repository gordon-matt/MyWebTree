using MyWebTree.Localization;
using MyWebTree.Models;

namespace MyWebTree.Layout;

/// <summary>Short labels ("Sister", "Grandfather") for the people drawn around the focus person.</summary>
public static class KinshipLabeler
{
    /// <summary>Labels each person by how they relate to <paramref name="focusId"/>, such as Sister or Grandfather. Placeholders are skipped.</summary>
    /// <param name="people">The people who were drawn, keyed by id.</param>
    /// <param name="focusId">The person the labels are from. An unknown id returns no labels.</param>
    /// <returns>Person id to label. The focus person is not included.</returns>
    public static IReadOnlyDictionary<string, string> Label(IReadOnlyDictionary<string, PersonData> people, string focusId)
    {
        var labels = new Dictionary<string, string>(StringComparer.Ordinal);
        if (!people.TryGetValue(focusId, out var focus))
        {
            return labels;
        }

        foreach (string id in people.Keys)
        {
            if (id == focusId || people[id].IsPlaceholder)
            {
                continue;
            }

            string label = Describe(people, focus, people[id]);
            if (label.Length > 0)
            {
                labels[id] = label;
            }
        }

        return labels;
    }

    private static string Describe(IReadOnlyDictionary<string, PersonData> people, PersonData focus, PersonData person)
    {
        if (focus.Spouses.Contains(person.Id))
        {
            return Word(person.Gender, MyWebTreeCoreStrings.Kinship.Husband, MyWebTreeCoreStrings.Kinship.Wife, MyWebTreeCoreStrings.Kinship.Spouse);
        }

        if (focus.Parents.Contains(person.Id))
        {
            return Word(person.Gender, MyWebTreeCoreStrings.Kinship.Father, MyWebTreeCoreStrings.Kinship.Mother, MyWebTreeCoreStrings.Kinship.Parent);
        }

        if (focus.Children.Contains(person.Id))
        {
            return Word(person.Gender, MyWebTreeCoreStrings.Kinship.Son, MyWebTreeCoreStrings.Kinship.Daughter, MyWebTreeCoreStrings.Kinship.Child);
        }

        if (Siblings(people, focus.Id).Contains(person.Id))
        {
            return Word(person.Gender, MyWebTreeCoreStrings.Kinship.Brother, MyWebTreeCoreStrings.Kinship.Sister, MyWebTreeCoreStrings.Kinship.Sibling);
        }

        if (focus.Parents.Any(parentId => people.TryGetValue(parentId, out var parent) && parent.Parents.Contains(person.Id)))
        {
            return Word(person.Gender, MyWebTreeCoreStrings.Kinship.Grandfather, MyWebTreeCoreStrings.Kinship.Grandmother, MyWebTreeCoreStrings.Kinship.Grandparent);
        }

        if (focus.Children.Any(childId => people.TryGetValue(childId, out var child) && child.Children.Contains(person.Id)))
        {
            return Word(person.Gender, MyWebTreeCoreStrings.Kinship.Grandson, MyWebTreeCoreStrings.Kinship.Granddaughter, MyWebTreeCoreStrings.Kinship.Grandchild);
        }

        var aunts = focus.Parents.SelectMany(parentId => Siblings(people, parentId)).ToHashSet(StringComparer.Ordinal);
        if (aunts.Contains(person.Id))
        {
            return Word(person.Gender, MyWebTreeCoreStrings.Kinship.Uncle, MyWebTreeCoreStrings.Kinship.Aunt, MyWebTreeCoreStrings.Kinship.AuntOrUncle);
        }

        if (Siblings(people, focus.Id).Any(siblingId => people.TryGetValue(siblingId, out var sibling) && sibling.Children.Contains(person.Id)))
        {
            return Word(person.Gender, MyWebTreeCoreStrings.Kinship.Nephew, MyWebTreeCoreStrings.Kinship.Niece, MyWebTreeCoreStrings.Kinship.Nibling);
        }

        if (aunts.Any(auntId => people.TryGetValue(auntId, out var aunt) && aunt.Children.Contains(person.Id)))
        {
            return MyWebTreeText.Text(MyWebTreeCoreStrings.Kinship.Cousin);
        }

        if (focus.Children.Any(childId => people.TryGetValue(childId, out var child) && child.Spouses.Contains(person.Id)))
        {
            return Word(person.Gender, MyWebTreeCoreStrings.Kinship.SonInLaw, MyWebTreeCoreStrings.Kinship.DaughterInLaw, MyWebTreeCoreStrings.Kinship.ChildInLaw);
        }

        if (focus.Spouses.Any(spouseId => people.TryGetValue(spouseId, out var spouse) && spouse.Parents.Contains(person.Id)))
        {
            return Word(person.Gender, MyWebTreeCoreStrings.Kinship.FatherInLaw, MyWebTreeCoreStrings.Kinship.MotherInLaw, MyWebTreeCoreStrings.Kinship.ParentInLaw);
        }

        if (Siblings(people, focus.Id).Any(siblingId => people.TryGetValue(siblingId, out var sibling) && sibling.Spouses.Contains(person.Id)))
        {
            return Word(person.Gender, MyWebTreeCoreStrings.Kinship.BrotherInLaw, MyWebTreeCoreStrings.Kinship.SisterInLaw, MyWebTreeCoreStrings.Kinship.SiblingInLaw);
        }

        return string.Empty;
    }

    private static HashSet<string> Siblings(IReadOnlyDictionary<string, PersonData> people, string id)
    {
        var siblings = new HashSet<string>(StringComparer.Ordinal);
        if (!people.TryGetValue(id, out var person))
        {
            return siblings;
        }

        foreach (string parentId in person.Parents)
        {
            if (!people.TryGetValue(parentId, out var parent))
            {
                continue;
            }

            foreach (string childId in parent.Children)
            {
                if (childId != id)
                {
                    siblings.Add(childId);
                }
            }
        }

        return siblings;
    }

    private static string Word(Gender gender, string male, string female, string neutral) =>
        MyWebTreeText.Text(gender switch
        {
            Gender.Male => male,
            Gender.Female => female,
            _ => neutral,
        });
}
