using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TestFrameworkProject.Core.Models;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.Core.Driver.DriverBuilders;

public class ChromeDriverBuilder : WebDriverBuilder
{
    public override IWebDriver Build(DriverSettings settings)
    {
        LogBuild();
        var options = new ChromeOptions();
        
        options.PageLoadStrategy = settings.LoadStrategy;

        if (settings.Maximize)
            options.AddArgument("--start-maximized");

        if (settings.Incognito)
            options.AddArgument("--incognito");
            
        options.AddArgument($"--lang={settings.Locale}");

        var driver = new ChromeDriver(options);
        Logger.Debug("[DRIVER CREATED] Chrome");
        return driver;
    }
}