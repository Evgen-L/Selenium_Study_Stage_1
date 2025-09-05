using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace TaskTwoTestProject.Utils;

public static class AlertHelper
{
    public static bool IsAlertPresent(TimeSpan? timeout = null)
    {
        try
        {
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
        return WaitHelper.WaitForAlert(timeout);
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

    public static void SendKeysToAlertAndAccept(string text)
    {
        Logger.Debug($"[ALERT] Sending keys and accepting: '{text}'");
        var alert = DriverManager.Instance.GetDriver().SwitchTo().Alert();
        alert.SendKeys(text);
        alert.Accept();
    }

    public static void SendKeysToAlert(string text)
    {
        Logger.Debug($"[ALERT] Sending keys to alert: '{text}'");
        DriverManager.Instance.GetDriver().SwitchTo().Alert().SendKeys(text);
    }
}