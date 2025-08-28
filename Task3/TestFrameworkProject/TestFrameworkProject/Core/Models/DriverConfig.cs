namespace TaskTwoTestProject.Models;

public class DriverConfig
{
    public BrowserType Browser { get; set; }
    public DriverSettings DriverSettings { get; set; }
}

public enum BrowserType
{
    Chrome,
    Edge,
    Firefox,
}