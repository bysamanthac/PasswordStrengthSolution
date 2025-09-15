using Xunit;
using PasswordStrengthLib;
using System;

namespace PasswordStrengthTests
{
    public class PasswordCheckerTests
    {
        [Fact]
        public void EmptyPassword_ReturnsIneligible()
        {
            Assert.Equal("INELIGIBLE", PasswordChecker.CheckStrength(""));
        }

        [Fact]
        public void OnlyUppercase_ReturnsWeak()
        {
            Assert.Equal("WEAK", PasswordChecker.CheckStrength("ABC"));
        }

        [Fact]
        public void OnlyLowercase_ReturnsWeak()
        {
            Assert.Equal("WEAK", PasswordChecker.CheckStrength("abc"));
        }

        [Fact]
        public void OnlyDigits_ReturnsWeak()
        {
            Assert.Equal("WEAK", PasswordChecker.CheckStrength("12345"));
        }

        [Fact]
        public void OnlySymbols_ReturnsWeak()
        {
            Assert.Equal("WEAK", PasswordChecker.CheckStrength("@#$"));
        }

        [Fact]
        public void UppercaseAndLowercase_ReturnsMedium()
        {
            Assert.Equal("MEDIUM", PasswordChecker.CheckStrength("Abc"));
        }

        [Fact]
        public void LowercaseAndDigit_ReturnsMedium()
        {
            Assert.Equal("MEDIUM", PasswordChecker.CheckStrength("abc1"));
        }

        [Fact]
        public void DigitAndSymbol_ReturnsMedium()
        {
            Assert.Equal("MEDIUM", PasswordChecker.CheckStrength("1@"));
        }

        [Fact]
        public void UpperLowerDigit_ReturnsMedium()
        {
            Assert.Equal("MEDIUM", PasswordChecker.CheckStrength("Ab1"));
        }

        [Fact]
        public void StrongPassword_ReturnsStrong()
        {
            Assert.Equal("STRONG", PasswordChecker.CheckStrength("Ab1@"));
        }

        [Fact]
        public void GenerateV4_ReturnsValidUuid()
        {
            var uuid = UuidGenerator.GenerateV4();
            // Check format: 8-4-4-4-12 hex digits
            Assert.Matches(@"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-4[0-9a-fA-F]{3}-[89abAB][0-9a-fA-F]{3}-[0-9a-fA-F]{12}$", uuid);
        }

        [Fact]
        public void GenerateV4_ReturnsUniqueUuids()
        {
            var uuid1 = UuidGenerator.GenerateV4();
            var uuid2 = UuidGenerator.GenerateV4();
            Assert.NotEqual(uuid1, uuid2);
        }
    }
}
