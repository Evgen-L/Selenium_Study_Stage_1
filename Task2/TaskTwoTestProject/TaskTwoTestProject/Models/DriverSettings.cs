namespace TaskTwoTestProject.Models;

public class DriverSettings
{
    public string Browser { get; set; }
    public bool Headless { get; set; }
    public int Timeout { get; set; }
    public string HomeUrl { get; set; }
    public bool Maximize { get; set; }
    public bool Incognito { get; set; }
    public string Locale { get; set; }
}