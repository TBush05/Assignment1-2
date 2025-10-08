using Xunit;
using PasswordStrengthChecker;

namespace PasswordStrengthChecker.Tests
{
    public class PasswordValidatorTests
    {
        [Theory]
        [InlineData("", "INELIGIBLE")]
        [InlineData("    ", "INELIGIBLE")]
        [InlineData("abcdef", "WEAK")]             // only lowercase
        [InlineData("ABCDEF", "WEAK")]             // only uppercase
        [InlineData("123456", "WEAK")]             // only numbers
        [InlineData("@#$%^", "WEAK")]              // only symbols
        [InlineData("abcDEF", "MEDIUM")]           // lowercase + uppercase
        [InlineData("abc123", "MEDIUM")]           // lowercase + number
        [InlineData("abc!", "MEDIUM")]             // lowercase + symbol
        [InlineData("ABC123", "MEDIUM")]           // uppercase + number
        [InlineData("123!", "MEDIUM")]             // number + symbol
        [InlineData("Ab1!", "STRONG")]             // all criteria met
        [InlineData("A1!", "MEDIUM")]              // uppercase + number + symbol
        public void GetStrength_ReturnsCorrectStrength(string password, string expected)
        {
            var result = PasswordValidator.GetStrength(password);
            Assert.Equal(expected, result);
        }
    }
}
