using System.Globalization;
using System.Text;

namespace ChatCalcMvc.Services;

public interface INumberToWordsService
{
    string ToWords(double number);
}

public class NumberToWordsService : INumberToWordsService
{
    private static readonly string[] Units = { "Zero","One","Two","Three","Four","Five","Six","Seven","Eight","Nine","Ten","Eleven","Twelve","Thirteen","Fourteen","Fifteen","Sixteen","Seventeen","Eighteen","Nineteen" };
    private static readonly string[] Tens = { "Zero","Ten","Twenty","Thirty","Forty","Fifty","Sixty","Seventy","Eighty","Ninety" };

    public string ToWords(double number)
    {
        // Handle integer + fractional (limited, speak digits after decimal as single digits)
        bool negative = number < 0;
        number = Math.Abs(number);

        long integer = (long)Math.Floor(number + 1e-12);
        double fractional = Math.Abs(number - integer);

        var sb = new StringBuilder();
        if (negative) sb.Append("Minus ");

        sb.Append(IntToWords(integer));

        if (fractional > 1e-12)
        {
            sb.Append(" point");
            foreach (var ch in fractional.ToString("G17", CultureInfo.InvariantCulture).Split('.')[1])
            {
                sb.Append(' ').Append(Units[ch - '0']);
            }
        }
        return sb.ToString();
    }

    private static string IntToWords(long n)
    {
        if (n < 20) return Units[n];
        if (n < 100)
        {
            return Tens[n / 10] + ((n % 10 > 0) ? " " + Units[n % 10] : "");
        }
        if (n < 1000)
        {
            return Units[n / 100] + " Hundred" + ((n % 100 > 0) ? " " + IntToWords(n % 100) : "");
        }
        if (n < 1_000_000)
        {
            return IntToWords(n / 1000) + " Thousand" + ((n % 1000 > 0) ? " " + IntToWords(n % 1000) : "");
        }
        if (n < 1_000_000_000)
        {
            return IntToWords(n / 1_000_000) + " Million" + ((n % 1_000_000 > 0) ? " " + IntToWords(n % 1_000_000) : "");
        }
        return IntToWords(n / 1_000_000_000) + " Billion" + ((n % 1_000_000_000 > 0) ? " " + IntToWords(n % 1_000_000_000) : "");
    }
}
