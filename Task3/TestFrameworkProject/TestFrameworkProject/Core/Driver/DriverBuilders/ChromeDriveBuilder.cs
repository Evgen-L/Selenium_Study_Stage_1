using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TaskTwoTestProject.Models;

namespace TaskTwoTestProject.Core.DriverBuilders;

public class ChromeDriveBuilder : WebDriverBuilder
{
    public ChromeDriveBuilder(DriverSettings settings) : base(settings) { }

    public override IWebDriver Build()
    {
        var options = new ChromeOptions();

        if (_settings.Maximize)
            options.AddArgument("--start-maximized");

        if (_settings.Incognito)
            options.AddArgument("--incognito");
            
        options.AddArgument($"--lang={_settings.Locale}");

        var driver = new ChromeDriver(options);
        
        //Убрать после выполнения задания
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(_settings.Timeout);
        
        return driver;
    }
}