using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using TaskTwoTestProject.Models;

namespace TaskTwoTestProject.Core.DriverBuilders;

public class FirefoxDriverBuilder : WebDriverBuilder
{
    public FirefoxDriverBuilder(DriverSettings settings) : base(settings)
    {
    }

    public override IWebDriver Build()
    {
        var options = new FirefoxOptions();

        if (_settings.Incognito)
            options.AddArgument("--private");

        options.AddArgument($"--lang={_settings.Locale}");

        var driver = new FirefoxDriver(options);
        
        if (_settings.Maximize)
        {
            driver.Manage().Window.Maximize();
        }

        return driver;
    }
}