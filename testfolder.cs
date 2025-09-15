using Xunit;
using PasswordLibrary;

namespace PasswordLibrary.Tests
{
    public class PasswordCheckerTests
    {
        [Theory]
        [InlineData("", "INELIGABLE")]
        [InlineData("abc", "WEAK")]        // only lowercase
        [InlineData("ABC", "WEAK")]        // only uppercase
        [InlineData("123", "WEAK")]        // only digits
        [InlineData("@@@", "WEAK")]        // only symbols
        [InlineData("abcABC", "MEDIUM")]   // lower + upper
        [InlineData("abc123", "MEDIUM")]   // lower + digit
        [InlineData("abc@", "MEDIUM")]     // lower + symbol
        [InlineData("abcABC123", "MEDIUM")] // three criteria
        [InlineData("Abc123@", "STRONG")]  // all criteria
        public void TestPasswordStrength(string password, string expected)
        {
            string result = PasswordChecker.CheckPasswordStrength(password);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void TestUuidGeneration()
        {
            string uuid = PasswordChecker.GenerateUuidV4();
            Assert.True(System.Guid.TryParse(uuid, out _));
        }
    }
}
