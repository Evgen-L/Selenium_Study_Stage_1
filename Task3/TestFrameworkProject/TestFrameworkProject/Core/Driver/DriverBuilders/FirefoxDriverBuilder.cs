using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using TaskTwoTestProject.Models;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Core.DriverBuilders;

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