using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TestFrameworkProject.Core.Driver;

namespace TestFrameworkProject.Core.Utils;

public static class WaitHelper
{
    public static bool WaitForCondition(Func<IWebDriver, bool> condition, TimeSpan? timeout = null)
    {
        Logger.Debug("[WAIT] Waiting for condition (bool)");
        var wait = new WebDriverWait(DriverManager.Instance.GetDriver(), timeout ?? GetTimeoutFromConfig());
        return wait.Until(condition);
    }
    
    public static T WaitForCondition<T>(Func<IWebDriver, T> condition, TimeSpan? timeout = null) where T : class
    {
        Logger.Debug($"[WAIT] Waiting for condition (T): {typeof(T).Name}");
        var wait = new WebDriverWait(DriverManager.Instance.GetDriver(), timeout ?? GetTimeoutFromConfig());
        return wait.Until(condition);
    }
    
    public static IAlert? WaitForAlert(TimeSpan? timeout = null)
    {
        Logger.Debug("[WAIT] Waiting for alert to be present");
        return WaitForCondition(driver =>
        {
            try
            {
                return driver.SwitchTo().Alert();
            }
            catch (NoAlertPresentException)
            {
                return null;
            }
        }, timeout);
    }
    
    public static bool WaitForElementBeStable(By locator)
    {
        return WaitForCondition(driver =>
        {
            var element = driver.FindElement(locator);
            return !IsStale(element);
        }, TimeSpan.FromSeconds(ConfigManager.Instance.GetConfig().DriverConfig.DriverSettings.ElementStableTimeout));
    }
    
    private static bool IsStale(IWebElement element)
    {
        try
        {
            var tagName = element.TagName;
            return false;
        }
        catch (StaleElementReferenceException)
        {
            return true;
        }
    }

    private static TimeSpan GetTimeoutFromConfig()
    {
        return TimeSpan.FromSeconds(ConfigManager.Instance.GetConfig().DriverConfig.DriverSettings.Timeout);
    }
}