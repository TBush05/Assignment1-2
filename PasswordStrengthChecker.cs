using System;
using System.Linq;

namespace PasswordStrengthChecker
{
    public static class PasswordStrengthEvaluator
    {
        public enum Strength
        {
            INELIGIBLE, 
            WEAK,
            MEDIUM,
            STRONG
        }

        public static Strength Evaluate(string password)
        {
            if (password == null) throw new ArgumentNullException(nameof(password));

            int criteriaMet = 0;

            if (password.Any(char.IsUpper)) criteriaMet++;
            if (password.Any(char.IsLower)) criteriaMet++;
            if (password.Any(char.IsDigit)) criteriaMet++;
            if (password.Any(ch => !char.IsLetterOrDigit(ch))) criteriaMet++;

            return criteriaMet switch
            {
                0 => Strength.INELIGIBLE,
                1 => Strength.WEAK,
                2 or 3 => Strength.MEDIUM,
                4 => Strength.STRONG,
                _ => Strength.INELIGIBLE
            };
        }
    }
}
