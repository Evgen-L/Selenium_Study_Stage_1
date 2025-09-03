using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TaskTwoTestProject.Models;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Core.DriverBuilders;

public class ChromeDriverBuilder : WebDriverBuilder
{
    public ChromeDriverBuilder(DriverSettings settings) : base(settings) { }

    public override IWebDriver Build()
    {
        LogBuild();
        
        var options = new ChromeOptions();
        
        options.PageLoadStrategy = _settings.LoadStrategy;

        if (_settings.Maximize)
            options.AddArgument("--start-maximized");

        if (_settings.Incognito)
            options.AddArgument("--incognito");
            
        options.AddArgument($"--lang={_settings.Locale}");

        var driver = new ChromeDriver(options);
        Logger.Debug("[DRIVER CREATED] Chrome");
        return driver;
    }
}