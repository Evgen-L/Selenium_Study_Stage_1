using OpenQA.Selenium;
using TestFrameworkProject.Core.Driver;

namespace TestFrameworkProject.Core.Utils.BrowserUtils;

public static class AlertHelper
{
    public static bool WaitForAlertPresent()
    {
        try
        {
            var timeout = TimeSpan.FromSeconds(ConfigManager.Instance.GetConfig().DriverConfig.DriverSettings.AlertPresentTimeout);
            WaitForAlert(timeout);
            Logger.Debug("[ALERT] Alert is present");
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            Logger.Debug("[ALERT] Alert is not present");
            return false;
        }
    }

    public static string GetAlertText()
    {
        var text = DriverManager.Instance.GetDriver().SwitchTo().Alert().Text;
        Logger.Debug($"[ALERT] Got text: '{text}'");
        return text;
    }

    public static void AcceptAlert()
    {
        Logger.Debug("[ALERT] Accepting alert");
        DriverManager.Instance.GetDriver().SwitchTo().Alert().Accept();
    }

    public static void DismissAlert()
    {
        Logger.Debug("[ALERT] Dismissing alert");
        DriverManager.Instance.GetDriver().SwitchTo().Alert().Dismiss();
    }

    public static void SendKeysToAlert(string text)
    {
        Logger.Debug($"[ALERT] Sending keys to alert: '{text}'");
        DriverManager.Instance.GetDriver().SwitchTo().Alert().SendKeys(text);
    }
    
    private static IAlert? WaitForAlert(TimeSpan? timeout = null)
    {
        Logger.Debug("[WAIT] Waiting for alert to be present");
        return WaitHelper.WaitForCondition(driver =>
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
}