using OpenQA.Selenium;

namespace TaskTwoTestProject.Models;

public class DriverSettings
{
    public int Timeout { get; set; }
    public int ExpandSecondsTimeout { get; set; }
    public required string HomeUrl { get; set; }
    public bool Maximize { get; set; }
    public bool Incognito { get; set; }
    public required string Locale { get; set; }
    public PageLoadStrategy LoadStrategy { get; set; }
}