using System;
using System.Text.RegularExpressions;

namespace PasswordLibrary
{
    public static class PasswordChecker
    {
        /// <summary>
        /// Checks the strength of a given password based on the following criteria:
        /// - At least one uppercase letter
        /// - At least one lowercase letter
        /// - At least one digit
        /// - At least one special character
        /// The method returns:
        /// - "INELIGABLE" if no criteria are met
        /// - "WEAK" if one criteria is met
        /// - "MEDIUM" if two or three criteria are met
        /// - "STRONG" if all criteria are met
        /// </summary>
        /// <param name="password">The password string to evaluate.</param>
        /// <returns>A string describing the password strength.</returns>
        public static string CheckPasswordStrength(string password)
        {
            int criteriaMet = 0;

            if (Regex.IsMatch(password, "[A-Z]")) criteriaMet++;
            if (Regex.IsMatch(password, "[a-z]")) criteriaMet++;
            if (Regex.IsMatch(password, "[0-9]")) criteriaMet++;
            if (Regex.IsMatch(password, "[^a-zA-Z0-9]")) criteriaMet++;

            return criteriaMet switch
            {
                0 => "INELIGABLE",
                1 => "WEAK",
                2 or 3 => "MEDIUM",
                4 => "STRONG",
                _ => "INELIGABLE"
            };
        }
     /// <summary>
        /// Generates a valid version 4 UUID.
        /// Version 4 UUIDs are randomly generated and follow the standard UUID format.
        /// </summary>
        /// <returns>A string containing a valid version 4 UUID.</returns>
        public static string GenerateUuidV4()
        {
            return Guid.NewGuid().ToString();
        }
    }
}
