using OpenQA.Selenium;
using TaskTwoTestProject.Core;
using TaskTwoTestProject.Models;

namespace TaskTwoTestProject.Utils;

public class DriverManager : Singleton<DriverManager>
{
    private IWebDriver _driver;

    public IWebDriver GetDriver()
    {
        if (_driver == null)
        {
            var driverConfig = ConfigManager.Instance.GetConfig().DriverConfig;
            Logger.Debug($"[DRIVER INIT] Browser: {driverConfig.Browser}, " +
                         $"URL: {driverConfig.DriverSettings.HomeUrl} " +
                         $"Maximize: {driverConfig.DriverSettings.Maximize}, " +
                         $"Incognito: {driverConfig.DriverSettings.Incognito}");
            _driver = DriverFactory.CreateDriver(driverConfig);
        }
        
        return _driver;
    }

    public void GoToHome()
    {
        Logger.Debug("[DRIVER GOTO HOME]");
        Instance.GetDriver().Navigate().GoToUrl(ConfigManager.Instance.GetConfig().DriverConfig.DriverSettings.HomeUrl);
    }

    public void QuitDriver()
    {
        if (_driver is null) return;

        Logger.Debug("[DRIVER QUIT]");
        _driver.Quit();
        _driver = null;
    }
}