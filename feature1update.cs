using System.Text.RegularExpressions;

namespace feature1update
{
    public static class PasswordValidator
    {
        public static string GetStrength(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                return "INELIGIBLE";

            int criteriaMet = 0;

            if (Regex.IsMatch(password, "[A-Z]")) criteriaMet++;         // Has uppercase
            if (Regex.IsMatch(password, "[a-z]")) criteriaMet++;         // Has lowercase
            if (Regex.IsMatch(password, "[0-9]")) criteriaMet++;         // Has number
            if (Regex.IsMatch(password, "[^a-zA-Z0-9]")) criteriaMet++;  // Has symbol

            return criteriaMet switch
            {
                0 => "INELIGIBLE",
                1 => "WEAK",
                2 or 3 => "MEDIUM",
                4 => "STRONG",
                _ => "INELIGIBLE"
            };
        }
    }
}
