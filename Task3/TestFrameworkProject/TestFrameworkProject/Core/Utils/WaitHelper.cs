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
        var wait = new WebDriverWait(Driver, timeout ?? DefaultTimeout);
        return wait.Until(ExpectedConditions.ElementIsVisible(locator));
    }
    
    public static IWebElement WaitForElementToBeClickable(By locator, TimeSpan? timeout = null)
    {
        var wait = new WebDriverWait(Driver, timeout ?? DefaultTimeout);
        return wait.Until(ExpectedConditions.ElementToBeClickable(locator));
    }
    
    public static IWebElement WaitForElementExists(By locator, TimeSpan? timeout = null)
    {
        var wait = new WebDriverWait(Driver, timeout ?? DefaultTimeout);
        return wait.Until(ExpectedConditions.ElementExists(locator));
    }
    
    public static bool WaitForElementToBeInvisible(By locator, TimeSpan? timeout = null)
    {
        var wait = new WebDriverWait(Driver, timeout ?? DefaultTimeout);
        return wait.Until(ExpectedConditions.InvisibilityOfElementLocated(locator));
    }
    
    public static bool WaitForCondition(Func<IWebDriver, bool> condition, TimeSpan? timeout = null)
    {
        var wait = new WebDriverWait(Driver, timeout ?? DefaultTimeout);
        return wait.Until(condition);
    }
}