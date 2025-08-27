using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using TaskTwoTestProject.Models;

namespace TaskTwoTestProject.Core.DriverBuilders;

public class EdgeDriverBuilder : WebDriverBuilder
{
    public EdgeDriverBuilder(DriverSettings settings) : base(settings)
    {
    }

    public override IWebDriver Build()
    {
       EdgeOptions options = new EdgeOptions(); 
       
       if (_settings.Maximize)
           options.AddArgument("--start-maximized");

       if (_settings.Incognito)
           options.AddArgument("--inprivate");

       options.AddArgument($"--lang={_settings.Locale}");

       var driver = new EdgeDriver(options);
       driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(_settings.Timeout);

       return driver;
    }
}