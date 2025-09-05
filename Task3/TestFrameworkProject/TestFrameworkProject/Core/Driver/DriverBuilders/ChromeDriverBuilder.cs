using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TaskTwoTestProject.Models;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Core.DriverBuilders;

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