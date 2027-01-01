namespace DevKit.Validators
{
    public static class CpfValidator
    {
        public static bool IsValid(string? cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return false;
            cpf = new string(cpf.Where(char.IsDigit).ToArray());
            if (cpf.Length != 11)
                return false;
            if (cpf.Distinct().Count() == 1)
                return false;
            var firstDigit = CalculateDigit(cpf[..9], 10);
            var secondDigit = CalculateDigit(cpf[..10], 11);
            return cpf[9] - '0' == firstDigit
                && cpf[10] - '0' == secondDigit;
        }
        private static int CalculateDigit(string value, int weight)
        {
            var sum = value
                .Select((digit, index) => (digit - '0') * (weight - index))
                .Sum();
            var remainder = sum % 11;
            return remainder < 2 ? 0 : 11 - remainder;
        }
    }
}
