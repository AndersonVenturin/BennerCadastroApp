using System.Linq;

namespace Benner.CadastroApp.Utils
{
    public static class CpfValidator
    {
        public static bool IsValid(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf)) return false;

            cpf = cpf.Replace(".", "").Replace("-", "");

            if (cpf.Length != 11 || cpf.All(c => c == cpf[0]))
                return false;

            var numbers = cpf.Select(c => int.Parse(c.ToString())).ToArray();

            var sum = 0;
            for (int i = 0; i < 9; i++)
                sum += numbers[i] * (10 - i);

            var result = sum % 11;
            var firstDigit = result < 2 ? 0 : 11 - result;
            if (numbers[9] != firstDigit)
                return false;

            sum = 0;
            for (int i = 0; i < 10; i++)
                sum += numbers[i] * (11 - i);

            result = sum % 11;
            var secondDigit = result < 2 ? 0 : 11 - result;
            if (numbers[10] != secondDigit)
                return false;

            return true;
        }
    }
}
