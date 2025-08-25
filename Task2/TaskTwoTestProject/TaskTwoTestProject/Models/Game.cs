namespace TaskTwoTestProject.Models;

public class Game : IEquatable<Game>
{
    public string Name { get; }
    public DateTime ReleaseDate { get; }
    public double Price { get; }
    public string Currency { get; }

    public Game(string name, DateTime releaseDate, double price, string currency)
    {
        Name = name;
        ReleaseDate = releaseDate;
        Price = price;
        Currency = currency;
    }

    public override bool Equals(object obj) => Equals(obj as Game);

    public bool Equals(Game other)
    {
        if (other == null) return false;

        return Name == other.Name &&
               ReleaseDate == other.ReleaseDate &&
               Price == other.Price &&
               Currency == other.Currency;
    }
    
    public override string ToString() => $"{Name} - {ReleaseDate} - {Price} - {Currency}";
}