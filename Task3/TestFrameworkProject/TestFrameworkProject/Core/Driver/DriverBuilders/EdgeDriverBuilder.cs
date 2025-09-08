using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using TestFrameworkProject.Core.Models;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.Core.Driver.DriverBuilders;

public class EdgeDriverBuilder : WebDriverBuilder
{
    public override IWebDriver Build(DriverSettings settings)
    {
        LogBuild();
        EdgeOptions options = new EdgeOptions();
        
        options.PageLoadStrategy = settings.LoadStrategy;

        if (settings.Maximize)
            options.AddArgument("--start-maximized");

        if (settings.Incognito)
            options.AddArgument("--inprivate");

        options.AddArgument($"--lang={settings.Locale}");

        var driver = new EdgeDriver(options);
        Logger.Debug("[DRIVER CREATED] Edge");
        return driver;
    }
}