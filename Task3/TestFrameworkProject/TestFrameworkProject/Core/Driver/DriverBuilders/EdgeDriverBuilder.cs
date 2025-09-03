using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using TaskTwoTestProject.Models;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Core.DriverBuilders;

public class EdgeDriverBuilder : WebDriverBuilder
{
    public EdgeDriverBuilder(DriverSettings settings) : base(settings)
    {
    }

    public override IWebDriver Build()
    {
        LogBuild();
        EdgeOptions options = new EdgeOptions();
        
        options.PageLoadStrategy = _settings.LoadStrategy;

        if (_settings.Maximize)
            options.AddArgument("--start-maximized");

        if (_settings.Incognito)
            options.AddArgument("--inprivate");

        options.AddArgument($"--lang={_settings.Locale}");

        var driver = new EdgeDriver(options);

        Logger.Debug($"[DRIVER CREATED] Edge");

        return driver;
    }
}