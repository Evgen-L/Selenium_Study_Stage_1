using System.Globalization;
using System.Text.RegularExpressions;

namespace TaskTwoTestProject.Utils;

public static class PriceParser
{
    public static (double price, string currency) ParsePrice(string priceText)
    {
        if (string.IsNullOrWhiteSpace(priceText))
            return (0, "N/A");

        priceText = priceText.Trim();

        if (priceText.Equals("Free", StringComparison.OrdinalIgnoreCase))
            return (0, "FREE");
        
        var match = Regex.Match(priceText, @"([\d\.,]+)\s*([^\d\s\.]+)");
        if (!match.Success)
            return (0, "N/A");

        string numberPart = match.Groups[1].Value;
        string currencyPart = match.Groups[2].Value.Trim();
        
        double.TryParse(numberPart.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double price);

        return (price, string.IsNullOrEmpty(currencyPart) ? "N/A" : currencyPart);
    }
}