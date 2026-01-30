using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace GSA.Model
{
    public class ValueValidator
    {
        public static bool IsValidPhoneNumber(string telephone)
        {
            if (string.IsNullOrWhiteSpace(telephone))
                return false;

            string pattern = "(8|9)[0-9]{8}";
            return Regex.IsMatch(telephone, pattern);
        }
        
        static bool invalid = false;
        public static bool IsValidEmail(string email)
        {
            invalid = false;
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Use IdnMapping class to convert Unicode domain names.
            try
            {
                email = Regex.Replace(email, @"(@)(.+)$", DomainMapper,
                                      RegexOptions.None, TimeSpan.FromMilliseconds(200));
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }

            if (invalid)
                return false;

            // Return true if strIn is in valid email format.
            try
            {
                return Regex.IsMatch(email,
                      @"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                      @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-0-9a-z]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$",
                      RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        private static string DomainMapper(Match match)
        {
            // IdnMapping class with default property values.
            IdnMapping idn = new IdnMapping();

            string domainName = match.Groups[2].Value;
            try
            {
                domainName = idn.GetAscii(domainName);
            }
            catch (ArgumentException)
            {
                invalid = true;
            }
            return match.Groups[1].Value + domainName;
        }

        public static bool IsStrongPassword(string passwd)
        {
            if (passwd == null)
                return false;

            string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,32}$";
            return Regex.IsMatch(passwd, pattern);
        }

        public static bool IsValidAplhaText(string chaine)
        {
            string pattern = "[a-zA-ZÇüéâäàåçêëèïîìÄÅÉæÆôöòûùÿÖÜáíóú]{3,50}";
            return Regex.IsMatch(chaine, pattern);
        }

        public static bool IsValidAplhaNumericText(string chaine)
        {
            string pattern = "[a-zA-ZÇüéâäàåçêëèïîìÄÅÉæÆôöòûùÿÖÜáíóú][a-zA-Z0-9ÇüéâäàåçêëèïîìÄÅÉæÆôöòûùÿÖÜáíóú]{2,50}";
            return Regex.IsMatch(chaine, pattern);
        }

        public static bool IsValidSchoolYear(string annee)
        {
            if (annee.Length != 9)
                return false;

            var parts = annee.Split('-');

            if (parts.Length != 2)
                return false;

            int first;
            if (parts[0].Length != 4 || !int.TryParse(parts[0], out first))
                return false;

            int second = 0;

            if (parts[1].Length != 4 || !int.TryParse(parts[1], out second))
                return false;

            return second == first + 1;
        }

        public static bool IsValidISOCode3(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return false;

            var pattern = "[a-zA-Z]{3,3}";
            return Regex.IsMatch(code, pattern);
        }

        public static bool IsValidCerniIDPattern(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return false;

            var pattern = "[0-9Xx-]{23,27}";
            return Regex.IsMatch(code, pattern);
        }

    }
}
