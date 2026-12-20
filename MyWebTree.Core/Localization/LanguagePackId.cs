using Localize;

namespace MyWebTree.Localization;

/// <summary>Indonesian text for kinship labels and family-rule messages.</summary>
[LocalizePack]
public sealed class LanguagePackId : ILanguagePack
{
    /// <summary>The Indonesian strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "id";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [MyWebTreeCoreStrings.Kinship.Husband] = "Suami",
        [MyWebTreeCoreStrings.Kinship.Wife] = "Istri",
        [MyWebTreeCoreStrings.Kinship.Spouse] = "Pasangan",
        [MyWebTreeCoreStrings.Kinship.Father] = "Ayah",
        [MyWebTreeCoreStrings.Kinship.Mother] = "Ibu",
        [MyWebTreeCoreStrings.Kinship.Parent] = "Orang tua",
        [MyWebTreeCoreStrings.Kinship.Son] = "Putra",
        [MyWebTreeCoreStrings.Kinship.Daughter] = "Putri",
        [MyWebTreeCoreStrings.Kinship.Child] = "Anak",
        [MyWebTreeCoreStrings.Kinship.Brother] = "Saudara laki-laki",
        [MyWebTreeCoreStrings.Kinship.Sister] = "Saudara perempuan",
        [MyWebTreeCoreStrings.Kinship.Sibling] = "Saudara",
        [MyWebTreeCoreStrings.Kinship.Grandfather] = "Kakek",
        [MyWebTreeCoreStrings.Kinship.Grandmother] = "Nenek",
        [MyWebTreeCoreStrings.Kinship.Grandparent] = "Kakek atau nenek",
        [MyWebTreeCoreStrings.Kinship.Grandson] = "Cucu laki-laki",
        [MyWebTreeCoreStrings.Kinship.Granddaughter] = "Cucu perempuan",
        [MyWebTreeCoreStrings.Kinship.Grandchild] = "Cucu",
        [MyWebTreeCoreStrings.Kinship.Uncle] = "Paman",
        [MyWebTreeCoreStrings.Kinship.Aunt] = "Bibi",
        [MyWebTreeCoreStrings.Kinship.AuntOrUncle] = "Paman atau bibi",
        [MyWebTreeCoreStrings.Kinship.Nephew] = "Keponakan laki-laki",
        [MyWebTreeCoreStrings.Kinship.Niece] = "Keponakan perempuan",
        [MyWebTreeCoreStrings.Kinship.Nibling] = "Keponakan",
        [MyWebTreeCoreStrings.Kinship.Cousin] = "Sepupu",
        [MyWebTreeCoreStrings.Kinship.SonInLaw] = "Menantu laki-laki",
        [MyWebTreeCoreStrings.Kinship.DaughterInLaw] = "Menantu perempuan",
        [MyWebTreeCoreStrings.Kinship.ChildInLaw] = "Menantu",
        [MyWebTreeCoreStrings.Kinship.FatherInLaw] = "Ayah mertua",
        [MyWebTreeCoreStrings.Kinship.MotherInLaw] = "Ibu mertua",
        [MyWebTreeCoreStrings.Kinship.ParentInLaw] = "Orang tua mertua",
        [MyWebTreeCoreStrings.Kinship.BrotherInLaw] = "Ipar laki-laki",
        [MyWebTreeCoreStrings.Kinship.SisterInLaw] = "Ipar perempuan",
        [MyWebTreeCoreStrings.Kinship.SiblingInLaw] = "Ipar",
        [MyWebTreeCoreStrings.Rules.PersonGone] = "Orang itu sudah tidak ada di pohon.",
        [MyWebTreeCoreStrings.Rules.AlreadySpouses] = "Keduanya sudah menjadi pasangan.",
        [MyWebTreeCoreStrings.Rules.ChooseRelative] = "Pilih kerabat yang akan ditambahkan.",
        [MyWebTreeCoreStrings.Rules.CannotLinkSelf] = "Seseorang tidak dapat ditautkan ke dirinya sendiri.",
        [MyWebTreeCoreStrings.Rules.ChooseLink] = "Pilih tautan yang akan dibuat.",
        [MyWebTreeCoreStrings.Rules.NotLinked] = "Keduanya tidak tertaut.",
        [MyWebTreeCoreStrings.Rules.NeedOneOrTwoParents] = "Satu set orang tua membutuhkan satu atau dua orang.",
        [MyWebTreeCoreStrings.Rules.ListsSameParentTwice] = "{0} mencantumkan orang tua yang sama dua kali.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasBirthParents] = "{0} sudah memiliki orang tua kandung.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasThatSet] = "{0} sudah memiliki set orang tua itu.",
        [MyWebTreeCoreStrings.Rules.SetGone] = "Set orang tua itu sudah tidak ada.",
        [MyWebTreeCoreStrings.Rules.AlreadyParentAndChild] = "Keduanya sudah menjadi orang tua dan anak.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParents] = "{0} sudah memiliki dua orang tua.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasTwoParentsInThatFamily] = "{0} sudah memiliki dua orang tua di keluarga itu.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasFather] = "{0} sudah memiliki ayah.",
        [MyWebTreeCoreStrings.Rules.AlreadyHasMother] = "{0} sudah memiliki ibu.",
        [MyWebTreeCoreStrings.Rules.CannotRelateToSelf] = "{0} tidak dapat berkerabat dengan dirinya sendiri.",
        [MyWebTreeCoreStrings.Rules.TwoSetsSameId] = "{0} memiliki dua set orang tua dengan id yang sama.",
        [MyWebTreeCoreStrings.Rules.MoreThanTwoParents] = "{0} memiliki lebih dari dua orang tua.",
        [MyWebTreeCoreStrings.Rules.SameSetMoreThanOnce] = "{0} memiliki set orang tua yang sama lebih dari sekali.",
        [MyWebTreeCoreStrings.Rules.ParentsDatedBeforeBirth] = "Orang tua {0} bertanggal sebelum kelahirannya.",
        [MyWebTreeCoreStrings.Rules.ParentChildBothWays] = "Tautan orang tua dan anak harus menunjuk ke kedua arah.",
        [MyWebTreeCoreStrings.Rules.MarriageBothWays] = "Pernikahan harus dicatat untuk kedua orang.",
        [MyWebTreeCoreStrings.Rules.MarriedAndDescended] = "{0} tidak dapat sekaligus menikah dengan seseorang dan menjadi keturunannya.",
        [MyWebTreeCoreStrings.Rules.OwnAncestor] = "Itu akan membuat {0} menjadi leluhur dirinya sendiri.",
        [MyWebTreeCoreStrings.Rules.DeathBeforeBirth] = "Kematian {0} bertanggal sebelum kelahirannya.",
        [MyWebTreeCoreStrings.Rules.NotLinkedInThatSet] = "Keduanya tidak tertaut di set orang tua itu.",
        [MyWebTreeCoreStrings.Rules.ParentInMoreThanOneSet] = "{0} adalah orang tua {1} di lebih dari satu set. Pilih mana yang dilepas.",
        [MyWebTreeCoreStrings.Rules.BornBefore] = "{0} lahir sebelum {1}.",
        [MyWebTreeCoreStrings.Rules.DiedBeforeBorn] = "{0} meninggal sebelum {1} lahir.",
        [MyWebTreeCoreStrings.Rules.OtherParentGone] = "Orang tua yang lain sudah tidak ada di pohon.",
        [MyWebTreeCoreStrings.Rules.OtherParentMustBeSpouse] = "Orang tua yang lain harus merupakan pasangan.",
        [MyWebTreeCoreStrings.Rules.GivePersonAName] = "Beri orang ini sebuah nama.",
        [MyWebTreeCoreStrings.Rules.NamesTooLong] = "Nama paling panjang {0} karakter.",
        [MyWebTreeCoreStrings.Rules.DeathDatedBeforeBirth] = "Kematian tidak boleh bertanggal sebelum kelahiran.",
        [MyWebTreeCoreStrings.Rules.BirthPlaceTooLong] = "Tempat lahir terlalu panjang.",
        [MyWebTreeCoreStrings.Rules.DeathPlaceTooLong] = "Tempat meninggal terlalu panjang.",
        [MyWebTreeCoreStrings.Rules.PictureTooLong] = "Alamat gambar terlalu panjang.",
        [MyWebTreeCoreStrings.Rules.NotesTooLong] = "Catatan terlalu panjang.",
        [MyWebTreeCoreStrings.Display.NoLongerExists] = "Itu sudah tidak ada. Mungkin sudah dihapus.",
        [MyWebTreeCoreStrings.Display.NoPermission] = "Anda tidak punya izin untuk melakukan itu.",
        [MyWebTreeCoreStrings.Display.SignIn] = "Masuk untuk melanjutkan.",
        [MyWebTreeCoreStrings.Display.Conflict] = "Itu bentrok dengan sesuatu yang sudah ada.",
        [MyWebTreeCoreStrings.Display.InvalidValues] = "Beberapa nilai yang diberikan tidak valid.",
        [MyWebTreeCoreStrings.Display.Unavailable] = "Pohon keluarga sementara tidak tersedia.",
        [MyWebTreeCoreStrings.Display.TryAgain] = "Terjadi kesalahan. Coba lagi.",
    };
}