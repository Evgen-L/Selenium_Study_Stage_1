using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using TaskTwoTestProject.Models;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Core.DriverBuilders;

public class FirefoxDriverBuilder : WebDriverBuilder
{
    public FirefoxDriverBuilder(DriverSettings settings) : base(settings)
    {
    }

    public override IWebDriver Build()
    {
        LogBuild();
        var options = new FirefoxOptions();

        options.PageLoadStrategy = _settings.LoadStrategy;
        
        if (_settings.Incognito)
            options.AddArgument("--private");

        options.AddArgument($"--lang={_settings.Locale}");

        var driver = new FirefoxDriver(options);
        
        if (_settings.Maximize)
        {
            driver.Manage().Window.Maximize();
        }

        Logger.Debug($"[DRIVER CREATED] Firefox");
        return driver;
    }
}