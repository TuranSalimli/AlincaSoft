using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace AlincaSoftApi.Helpers;

/// <summary>URL slugs: lowercase latin letters, digits and single dashes. Azerbaijani letters are transliterated.</summary>
public static partial class SlugHelper
{
    public const int MaxLength = 100;

    private static readonly Dictionary<char, string> Letters = new()
    {
        ['ə'] = "e", ['ı'] = "i", ['ö'] = "o", ['ü'] = "u", ['ş'] = "s", ['ç'] = "c", ['ğ'] = "g",
        ['ß'] = "ss", ['æ'] = "ae", ['ø'] = "o", ['đ'] = "d", ['ł'] = "l"
    };

    // Russian (the titles of the Russian version) → latin
    private static readonly Dictionary<char, string> Cyrillic = new()
    {
        ['а'] = "a", ['б'] = "b", ['в'] = "v", ['г'] = "g", ['д'] = "d", ['е'] = "e", ['ё'] = "e", ['ж'] = "zh",
        ['з'] = "z", ['и'] = "i", ['й'] = "y", ['к'] = "k", ['л'] = "l", ['м'] = "m", ['н'] = "n", ['о'] = "o",
        ['п'] = "p", ['р'] = "r", ['с'] = "s", ['т'] = "t", ['у'] = "u", ['ф'] = "f", ['х'] = "h", ['ц'] = "ts",
        ['ч'] = "ch", ['ш'] = "sh", ['щ'] = "sch", ['ъ'] = "", ['ы'] = "y", ['ь'] = "", ['э'] = "e", ['ю'] = "yu",
        ['я'] = "ya"
    };

    public static bool IsValid(string? slug) =>
        !string.IsNullOrWhiteSpace(slug) && slug.Length <= MaxLength && ValidPattern().IsMatch(slug);

    /// <summary>"Startaplar üçün məhsul!" → "startaplar-ucun-mehsul". Empty when nothing usable is left.</summary>
    public static string Slugify(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        var builder = new StringBuilder(text.Length);
        foreach (var raw in text.Trim().Replace('İ', 'i').ToLowerInvariant().Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(raw) == UnicodeCategory.NonSpacingMark) continue;
            if (Letters.TryGetValue(raw, out var letter)) builder.Append(letter);
            else if (Cyrillic.TryGetValue(raw, out var cyrillic)) builder.Append(cyrillic);
            else builder.Append(raw);
        }

        // "ü" decomposes to "u" + a mark, but "ə", "ı" etc. do not, hence the map above.
        var slug = NotSlug().Replace(builder.ToString(), "-").Trim('-');
        if (slug.Length > MaxLength) slug = slug[..MaxLength].TrimEnd('-');
        return slug;
    }

    /// <summary>
    /// A given slug must be free (otherwise AlreadyExistsException); a blank one is made from the first usable text
    /// and gets -2, -3 ... when taken.
    /// </summary>
    public static async Task<string> ResolveAsync(
        string? requested, IEnumerable<string?> sources, string fallback, string objectName, Func<string, Task<bool>> exists)
    {
        if (!string.IsNullOrWhiteSpace(requested))
        {
            var slug = requested.Trim();
            if (await exists(slug))
                throw new AlreadyExistsException(ExceptionMessages.DuplicateFound(objectName, "Slug", slug));
            return slug;
        }

        var baseSlug = sources.Select(Slugify).FirstOrDefault(s => s.Length > 0) ?? fallback;
        var candidate = baseSlug;
        for (var number = 2; await exists(candidate); number++)
        {
            var suffix = $"-{number}";
            candidate = (baseSlug.Length + suffix.Length > MaxLength ? baseSlug[..(MaxLength - suffix.Length)].TrimEnd('-') : baseSlug) + suffix;
        }
        return candidate;
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex ValidPattern();

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NotSlug();
}
