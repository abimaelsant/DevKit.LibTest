using DevKit.Validators;

namespace DevKit.Tests
{
    public class CpfValidatorTests
    {
        [Theory]
        [InlineData("52998224725")]
        [InlineData("529.982.247-25")]
        public void IsValid_ShouldReturnTrueForValidCpf(string cpf)
        {
            var result = CpfValidator.IsValid(cpf);
            Assert.True(result);
        }

        [Theory]
        [InlineData("11111111111")]
        [InlineData("12345678900")]
        [InlineData("123")]
        [InlineData(null)]
        public void IsValid_ShouldReturnFalseForInvalidCpf(string? cpf)
        {
            var result = CpfValidator.IsValid(cpf);
            Assert.False(result);
        }
    }
}
