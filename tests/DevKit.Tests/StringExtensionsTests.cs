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
    }
}
