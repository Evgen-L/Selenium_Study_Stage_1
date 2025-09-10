using OpenQA.Selenium;

namespace TestFrameworkProject.Core.Models;

public class DriverSettings
{
    public int Timeout { get; set; }
    public int ExpandSecondsTimeout { get; set; }
    public int PageLoadingTimeout { get; set; }
    public int ElementStableTimeout { get; set; }
    public int AlertPresentTimeout { get; set; }
    public required string HomeUrl { get; set; }
    public bool Maximize { get; set; }
    public bool Incognito { get; set; }
    public required string Locale { get; set; }
    public PageLoadStrategy LoadStrategy { get; set; }
}