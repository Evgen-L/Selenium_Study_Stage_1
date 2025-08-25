namespace TaskTwoTestProject.Models;

public class DriverConfig
{
    public BrowserType Browser { get; set; }
    public DriverSettings DriverSettings { get; set; }
}

public enum BrowserType
{
    Chrome,
    Edge
}

public class DriverSettings
{
    public int Timeout { get; set; }
    public string HomeUrl { get; set; }
    public bool Maximize { get; set; }
    public bool Incognito { get; set; }
    public string Locale { get; set; }
}