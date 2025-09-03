using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace TaskTwoTestProject.Utils;

public static class AlertHelper
{
    private static IWebDriver Driver => DriverManager.Instance.GetDriver();

    public static bool IsAlertPresent(TimeSpan? timeout = null)
    {
        try
        {
            Logger.Debug("[ALERT] Checking if alert is present");
            WaitForAlertToBePresent(timeout);
            Logger.Debug("[ALERT] Alert is present");
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            Logger.Debug("[ALERT] Alert is not present");
            return false;
        }
    }

    public static IAlert? WaitForAlertToBePresent(TimeSpan? timeout = null)
    {
        Logger.Debug("[ALERT] Waiting for alert to be present");
        return WaitHelper.WaitForCondition(driver =>
        {
            try
            {
                return ExpectedConditions.AlertIsPresent().Invoke(driver);
            }
            catch
            {
                return null;
            }
        }, timeout);
    }

    public static string GetAlertText()
    {
        string text = Driver.SwitchTo().Alert().Text;
        Logger.Debug($"[ALERT] Got text: '{text}'");
        return text;
    }

    public static void AcceptAlert()
    {
        Logger.Debug("[ALERT] Accepting alert");
        Driver.SwitchTo().Alert().Accept();
    }

    public static void DismissAlert()
    {
        Logger.Debug("[ALERT] Dismissing alert");
        Driver.SwitchTo().Alert().Dismiss();
    }

    public static void SendKeysToAlertAndAccept(string text)
    {
        Logger.Debug($"[ALERT] Sending keys and accepting: '{text}'");
        var alert = Driver.SwitchTo().Alert();
        alert.SendKeys(text);
        alert.Accept();
    }

    public static void SendKeysToAlert(string text)
    {
        Logger.Debug($"[ALERT] Sending keys to alert: '{text}'");
        Driver.SwitchTo().Alert().SendKeys(text);
    }
}