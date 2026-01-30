using System.Globalization;
using System.Linq;
using System.Text;

namespace GSA.Extension
{
    public static class StringExtensions
    {
        public static string NoAccent(this string text)
        {
            return string.IsNullOrWhiteSpace(text) ? text : 
                string.Concat(text.Normalize(NormalizationForm.FormD).Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)).Normalize(NormalizationForm.FormC);
        }

        public static string ToProper(this string text)
        {
            var me = text.ToLowerInvariant();
            TextInfo ti = CultureInfo.CurrentCulture.TextInfo;
            return ti.ToTitleCase(me);
        }
    }
}
