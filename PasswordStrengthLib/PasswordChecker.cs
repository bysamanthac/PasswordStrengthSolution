using System;
using System.Linq;

namespace PasswordStrengthLib
{
    public static class PasswordChecker
    {
        /// <summary>
        /// Evaluates the strength of a given password by checking for the presence of uppercase letters,
        /// lowercase letters, digits, and symbols. Returns a string indicating the password's strength
        /// based on the number of criteria met.
        /// </summary>
        /// <param name="password">
        /// The password string to evaluate. If null or empty, the password is considered ineligible.
        /// </param>
        /// <returns>
        /// A string representing the password strength:
        /// "INELIGIBLE" if the password is null, empty, or meets no criteria;
        /// "WEAK" if only one criterion is met;
        /// "MEDIUM" if two or three criteria are met;
        /// "STRONG" if all four criteria are met.
        /// </returns>
        public static string CheckStrength(string password)
        {
            if (string.IsNullOrEmpty(password))
                return "INELIGIBLE";

            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSymbol = password.Any(ch => !char.IsLetterOrDigit(ch));

            int criteriaMet = Convert.ToInt32(hasUpper) +
                              Convert.ToInt32(hasLower) +
                              Convert.ToInt32(hasDigit) +
                              Convert.ToInt32(hasSymbol);

            return criteriaMet switch
            {
                0 => "INELIGIBLE",
                1 => "WEAK",
                2 => "MEDIUM",
                3 => "MEDIUM",
                4 => "STRONG",
                _ => "INELIGIBLE"
            };
        }
    }

    public static class UuidGenerator
    {
        /// <summary>
        /// Generates a valid version 4 UUID (Universally Unique Identifier) using random values.
        /// The UUID conforms to RFC 4122, with the version and variant bits set appropriately.
        /// </summary>
        /// <returns>
        /// A string representation of a version 4 UUID in the format xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx,
        /// where '4' indicates the version and 'y' is one of 8, 9, A, or B indicating the variant.
        /// </returns>
        public static string GenerateV4()
        {
            return Guid.NewGuid().ToString();
        }
    }
}
