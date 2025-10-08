using Xunit;
using PasswordStrengthChecker;

namespace feature1test
{
    public class PasswordValidatorTests
    {
        [Theory]
        // Passwords less than 8 characters are INELIGIBLE regardless of content
        [InlineData(null, "INELIGIBLE")]
        [InlineData("", "INELIGIBLE")]
        [InlineData("aB3!", "INELIGIBLE")]        // length = 4, meets criteria but too short
        [InlineData("abcD12!", "INELIGIBLE")]     // length = 7, meets criteria but too short
        [InlineData("1234567", "INELIGIBLE")]     // length = 7, only numbers
        [InlineData("abcdefg", "INELIGIBLE")]     // length = 7, only lowercase

        // Passwords 8 or more characters evaluated normally
        [InlineData("abcdefgh", "WEAK")]          // lowercase only, length=8
        [InlineData("ABCDEFGH", "WEAK")]          // uppercase only, length=8
        [InlineData("12345678", "WEAK")]          // numbers only, length=8
        [InlineData("@#$%^&*(", "WEAK")]          // symbols only, length=8
        [InlineData("abcDEFgh", "MEDIUM")]        // lowercase + uppercase, length=8
        [InlineData("abc12345", "MEDIUM")]        // lowercase + number, length=8
        [InlineData("abc!@#$%", "MEDIUM")]        // lowercase + symbol, length=8
        [InlineData("ABC12345", "MEDIUM")]        // uppercase + number, length=8
        [InlineData("1234!@#$", "MEDIUM")]        // number + symbol, length=8
        [InlineData("Ab1!efgh", "STRONG")]        // uppercase + lowercase + number + symbol, length=8
        [InlineData("A1!bcdef", "STRONG")]        // 4 criteria met, length=8

        public void GetStrength_ReturnsCorrectStrength(string password, string expected)
        {
            var actual = PasswordValidator.GetStrength(password);
            Assert.Equal(expected, actual);
        }
    }
}
