using DevKit.Extensions;

namespace DevKit.Tests
{
    public class StringExtensionsTests
    {
        [Fact]
        public void Capitalize_ShouldConvertFirstLetterToUppercase()
        {
            var result = "test".Capitalize();
            Assert.Equal("Test", result);
        }

        [Fact]
        public void IsNullOrEmpty_ShouldReturnTrueWhenValueIsNull()
        {
            string? value = null;
            var result = value.IsNullOrEmpty();
            Assert.True(result);
        }

        [Fact]
        public void ContainsOnlyLetters_ShouldReturnTrueWhenValueContainsOnlyLetters()
        {
            var result = "Test".ContainsOnlyLetters();
            Assert.True(result);
        }
        
        [Fact]
        public void ContainsOnlyLetters_ShouldReturnFalseWhenValueContainsNonLetters()
        {
            var result = "Test123".ContainsOnlyLetters();
            Assert.False(result);
        }
    }
}
