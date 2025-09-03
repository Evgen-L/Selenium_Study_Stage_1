using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace TaskTwoTestProject.Utils;

public static class WaitHelper
{
    private static IWebDriver Driver => DriverManager.Instance.GetDriver();
    private static TimeSpan DefaultTimeout => TimeSpan.FromSeconds(ConfigManager.GetWaitTime());
    
    public static IWebElement WaitForElementToBeVisible(By locator, TimeSpan? timeout = null)
    {
        Logger.Debug($"[WAIT] Waiting for element to be visible: {locator}");
        var wait = new WebDriverWait(Driver, timeout ?? DefaultTimeout);
        return wait.Until(ExpectedConditions.ElementIsVisible(locator));
    }
    
    public static IWebElement WaitForElementToBeClickable(By locator, TimeSpan? timeout = null)
    {
        Logger.Debug($"[WAIT] Waiting for element to be clickable: {locator}");
        var wait = new WebDriverWait(Driver, timeout ?? DefaultTimeout);
        return wait.Until(ExpectedConditions.ElementToBeClickable(locator));
    }
    
    public static IWebElement WaitForElementExists(By locator, TimeSpan? timeout = null)
    {
        Logger.Debug($"[WAIT] Waiting for element to exist: {locator}");
        var wait = new WebDriverWait(Driver, timeout ?? DefaultTimeout);
        return wait.Until(ExpectedConditions.ElementExists(locator));
    }
    
    public static bool WaitForElementToBeInvisible(By locator, TimeSpan? timeout = null)
    {
        Logger.Debug($"[WAIT] Waiting for element to be invisible: {locator}");
        var wait = new WebDriverWait(Driver, timeout ?? DefaultTimeout);
        return wait.Until(ExpectedConditions.InvisibilityOfElementLocated(locator));
    }
    
    public static bool WaitForCondition(Func<IWebDriver, bool> condition, TimeSpan? timeout = null)
    {
        Logger.Debug("[WAIT] Waiting for condition (bool)");
        var wait = new WebDriverWait(Driver, timeout ?? DefaultTimeout);
        return wait.Until(condition);
    }
    
    public static T WaitForCondition<T>(Func<IWebDriver, T> condition, TimeSpan? timeout = null) where T : class
    {
        Logger.Debug($"[WAIT] Waiting for condition (T): {typeof(T).Name}");
        var wait = new WebDriverWait(Driver, timeout ?? DefaultTimeout);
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
    
    public static bool WaitForElementBeStable(By locator, TimeSpan? timeout = null)
    {
        return WaitForCondition(driver =>
        {
            var element = driver.FindElement(locator);
            return !IsStale(element);
        }, timeout);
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
}