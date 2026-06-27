using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Ecommerce.Catalog.Application.Common;

internal static partial class SlugGenerator
{
    public static string Create(string value)
    {
        var normalized = value.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);

        foreach (var character in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }

        var slug = InvalidCharacters().Replace(builder.ToString(), "-").Trim('-');
        return RepeatedHyphens().Replace(slug, "-");
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex InvalidCharacters();

    [GeneratedRegex("-{2,}")]
    private static partial Regex RepeatedHyphens();
}
