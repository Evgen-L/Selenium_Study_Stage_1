namespace TestFrameworkProject.ProjectDemoQA.Models;

public class User : IEquatable<User>
{
    public string FirstName { get; }
    public string LastName { get; }
    public string Email { get; }
    public int Age { get; }
    public int Salary { get; }
    public string Department { get; }
    
    public User(string firstName, string lastName, string email, int age, int salary, string department)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Age = age;
        Salary = salary;
        Department = department;
    }

    public bool Equals(User? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return FirstName == other.FirstName && LastName == other.LastName && Email == other.Email && Age == other.Age && Salary == other.Salary && Department == other.Department;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((User)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(FirstName, LastName, Email, Age, Salary, Department);
    }
    
    public override string ToString() => $"{FirstName} {LastName} | {Email} | {Age} | {Salary} | {Department}";
}