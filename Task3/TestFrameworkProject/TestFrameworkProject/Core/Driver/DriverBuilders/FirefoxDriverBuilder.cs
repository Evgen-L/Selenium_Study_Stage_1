using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using TestFrameworkProject.Core.Models;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.Core.Driver.DriverBuilders;

public class FirefoxDriverBuilder : WebDriverBuilder
{
    public override IWebDriver Build(DriverSettings settings)
    {
        LogBuild();
        var options = new FirefoxOptions();

        options.PageLoadStrategy = settings.LoadStrategy;
        
        if (settings.Incognito)
            options.AddArgument("--private");

        options.AddArgument($"--lang={settings.Locale}");

        var driver = new FirefoxDriver(options);
        
        if (settings.Maximize)
        {
            driver.Manage().Window.Maximize();
        }

        Logger.Debug("[DRIVER CREATED] Firefox");
        return driver;
    }
}