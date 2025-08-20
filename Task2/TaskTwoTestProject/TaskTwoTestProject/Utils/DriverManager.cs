using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace TaskTwoTestProject.Utils;

public class DriverManager : Singleton<DriverManager>
{
    private IWebDriver _driver;

    public IWebDriver GetDriver()
    {
        if (_driver is null)
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--incognito");
            options.AddArgument("--lang=en");
            _driver = new ChromeDriver(options);
            _driver.Manage().Window.Maximize();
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