using OpenQA.Selenium;
using TestFrameworkProject.Core.Driver.DriverBuilders;
using TestFrameworkProject.Core.Models;

namespace TestFrameworkProject.Core.Driver;

public static class DriverFactory
{
    public static IWebDriver CreateDriver(DriverConfig driverConfig)
    {
        WebDriverBuilder builder = driverConfig.Browser switch
        {
            BrowserType.Chrome => new ChromeDriverBuilder(),
            BrowserType.Edge => new EdgeDriverBuilder(),
            BrowserType.Firefox => new FirefoxDriverBuilder(),
            _ => throw new ArgumentOutOfRangeException($"For the browser {driverConfig.Browser} does not support the creation of a driver")
        };

        return builder.Build(driverConfig.DriverSettings);
    }
}