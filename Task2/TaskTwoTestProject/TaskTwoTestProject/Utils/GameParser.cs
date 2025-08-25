using TaskTwoTestProject.Models;

namespace TaskTwoTestProject.Utils;

public static class GameParser
{
    public static Game Parse(string title, string releaseDateText, string priceText)
    {
        DateTime releaseDate = DateTime.TryParse(releaseDateText, out var parsedDate) ? parsedDate : DateTime.MinValue;

        var (price, currency) = PriceParser.ParsePrice(priceText);
        
        return new Game(title, releaseDate, price, currency);
    }
}