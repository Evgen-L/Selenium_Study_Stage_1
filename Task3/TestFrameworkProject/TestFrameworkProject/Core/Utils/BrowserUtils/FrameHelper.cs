using OpenQA.Selenium;
using TestFrameworkProject.Core.Driver;

namespace TestFrameworkProject.Core.Utils.BrowserUtils;

public static class FrameHelper
{
    public static void SwitchTo(By frameLocator)
    {
        WaitHelper.WaitForElementBeStable(frameLocator);
        
        Logger.Debug($"[FRAME SWITCH] locator: {frameLocator} ");
        var frameElement = DriverManager.Instance.GetDriver().FindElement(frameLocator);
        DriverManager.Instance.GetDriver().SwitchTo().Frame(frameElement);
    }

    public static void SwitchToDefault()
    {
        Logger.Debug("[FRAME SWITCH] DefaultContext");
        DriverManager.Instance.GetDriver().SwitchTo().DefaultContent();
    }
}