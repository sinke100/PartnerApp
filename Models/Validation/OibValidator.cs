namespace PartnerApp.Models.Validation
{
    public class OibValidator
    {
        public static bool IsValid(string? oib)
        {
            if (string.IsNullOrWhiteSpace(oib) || oib.Length != 11 || !oib.All(char.IsDigit))
                return false;

            int x = 10;
            for (int i = 0; i < 10; i++)
            {
                x += oib[i] - '0';
                x %= 10;
                if (x == 0) x = 10;
                x *= 2;
                x %= 11;
            }
            int control = oib[10] - '0';
            x = 11 - x;
            if (x == 1) x = 0;
            return x == control;
        }
    }
}
