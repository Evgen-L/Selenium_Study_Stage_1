using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TaskTwoTestProject.Core;
using TaskTwoTestProject.Models;

namespace TaskTwoTestProject.Utils;

public class DriverManager : Singleton<DriverManager>
{
    private IWebDriver _driver;
    private DriverConfig _config;
    
    public void SetSettings(DriverConfig config)
    {
        _config = config;
    }

    public IWebDriver GetDriver()
    {
        if (_driver == null)
        {
            DriverConfig config = _config ?? new DriverConfig
            {
                Browser = BrowserType.Chrome,
                DriverSettings =
                {
                    Timeout = 10,
                    HomeUrl = "https://store.steampowered.com/",
                    Maximize = true,
                    Incognito = true,
                    Locale = "en-US"
                }
            };

            var options = new ChromeOptions();

            if (settings.Maximize)
                options.AddArgument("--start-maximized");

            if (settings.Incognito)
                options.AddArgument("--incognito");
            
            options.AddArgument($"--lang={settings.Locale}");

            _driver = new ChromeDriver(options);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(settings.Timeout);
        }

        return _driver;
    }

    public void QuitDriver()
    {
        if (_driver is null) return;

        _driver.Quit();
        _driver = null;
    }
}