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
        FirefoxOptions options = new FirefoxOptions();

        if (_settings.Maximize)
            options.AddArgument("--start-maximized");

        if (_settings.Incognito)
            options.AddArgument("--private");

        options.AddArgument($"--lang={_settings.Locale}");

        var driver = new FirefoxDriver(options);
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(_settings.Timeout);

        return driver;
    }
}