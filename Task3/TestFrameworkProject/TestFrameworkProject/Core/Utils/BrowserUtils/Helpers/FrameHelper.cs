using OpenQA.Selenium;

namespace TaskTwoTestProject.Utils;

public static class FrameHelper
{
    private static IWebDriver Driver => DriverManager.Instance.GetDriver();

    public static void SwitchTo(By frameLocator)
    {
        Logger.Debug($"[FRAME SWITCH] locator: {frameLocator} ");
        var frameElement = Driver.FindElement(frameLocator);
        Driver.SwitchTo().Frame(frameElement);
    }

    public static void SwitchToDefault()
    {
        Logger.Debug($"[FRAME SWITCH] DefaultContext");
        Driver.SwitchTo().DefaultContent();
    }
}