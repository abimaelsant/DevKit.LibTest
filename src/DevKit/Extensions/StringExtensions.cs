namespace DevKit.Extensions
{
    public static class StringExtensions
    {
        public static bool IsNullOrEmpty(this string? value)
        {
            return string.IsNullOrEmpty(value);
        }
        public static string OnlyNumbers(this string value)
        {
            return new string([.. value.Where(char.IsDigit)]);
        }
        public static string Capitalize(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;
            return char.ToUpper(value[0]) + value[1..];
        }

        public static bool ContainsOnlyLetters(this string value)
        {
            return value.All(char.IsLetter);
        }
    }
}