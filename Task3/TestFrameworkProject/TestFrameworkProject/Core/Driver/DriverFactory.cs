using OpenQA.Selenium;
using TaskTwoTestProject.Core.DriverBuilders;
using TaskTwoTestProject.Models;

namespace TaskTwoTestProject.Core;

public static class DriverFactory
{
    public static IWebDriver CreateDriver(DriverConfig driverConfig)
    {
        WebDriverBuilder builder;
        
        switch (driverConfig.Browser)
        {
            case BrowserType.Chrome:
                builder = new ChromeDriverBuilder(driverConfig.DriverSettings);
            break;
            
            case BrowserType.Edge:
                builder = new EdgeDriverBuilder(driverConfig.DriverSettings);
                break;
            case BrowserType.Firefox:
                builder = new FirefoxDriverBuilder(driverConfig.DriverSettings);
                break;
            
            default:
                throw new ArgumentOutOfRangeException();
        }
        
        return builder.Build();
    }
}