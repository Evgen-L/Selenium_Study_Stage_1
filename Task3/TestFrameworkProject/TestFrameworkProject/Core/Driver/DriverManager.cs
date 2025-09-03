using OpenQA.Selenium;
using TaskTwoTestProject.Core;
using TaskTwoTestProject.Models;

namespace TaskTwoTestProject.Utils;

public class DriverManager : Singleton<DriverManager>
{
    private IWebDriver _driver;
    private DriverConfig _config;

    public IWebDriver GetDriver()
    {
        if (_driver == null)
        {
            _config = ConfigManager.GetConfig().DriverConfig;
            Logger.Debug($"[DRIVER INIT] Browser: {_config.Browser}, URL: {_config.DriverSettings.HomeUrl} Maximize: {_config.DriverSettings.Maximize}, Incognito: {_config.DriverSettings.Incognito}");
            _driver = DriverFactory.CreateDriver(_config);
        }
        
        return _driver;
    }

    public void GoToHome()
    {
        Logger.Debug("[DRIVER GOTO HOME]");
        Instance.GetDriver().Navigate().GoToUrl(_config.DriverSettings.HomeUrl);
    }

    public void QuitDriver()
    {
        if (_driver is null) return;

        Logger.Debug("[DRIVER QUIT]");
        _driver.Quit();
        _driver = null;
    }
}