using OpenQA.Selenium;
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
            _driver = DriverFactory.CreateDriver(_config);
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