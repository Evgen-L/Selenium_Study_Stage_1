using OpenQA.Selenium;
using TaskTwoTestProject.Core.DriverBuilders;
using TaskTwoTestProject.Models;

namespace TaskTwoTestProject.Core;

public static class DriverFactory
{
    public static IWebDriver CreateDriver(DriverConfig driverConfig)
    {
        WebDriverBuilder builder = driverConfig.Browser switch
        {
            BrowserType.Chrome => new ChromeDriverBuilder(),
            BrowserType.Edge => new EdgeDriverBuilder(),
            BrowserType.Firefox => new FirefoxDriverBuilder(),
            _ => throw new ArgumentOutOfRangeException()
        };

        return builder.Build(driverConfig.DriverSettings);
    }
}