namespace TaskTwoTestProject.Models;

public class Game : IEquatable<Game>
{
    public DateTime ReleaseDate { get; }
    public double Price { get; }
    public string Name { get; }
    
    public Game(string name, DateTime releaseDate, double price)
    {
        Name = name;
        ReleaseDate = releaseDate;
        Price = price;
    }
    
    public override bool Equals(object obj) => Equals(obj as Game);

    
    public bool Equals(Game other)
    {
        if (other == null) return false;

        return Name == other.Name &&
               ReleaseDate == other.ReleaseDate &&
               Price == other.Price;
    }
    
}