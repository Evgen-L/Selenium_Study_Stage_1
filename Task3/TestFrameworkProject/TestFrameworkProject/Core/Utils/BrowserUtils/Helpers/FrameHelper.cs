using OpenQA.Selenium;

namespace TaskTwoTestProject.Utils;

public static class FrameHelper
{
    private static IWebDriver Driver => DriverManager.Instance.GetDriver();

    public static void SwitchTo(By frameLocator)
    {
        IWebElement frameElement = Driver.FindElement(frameLocator);
        Driver.SwitchTo().Frame(frameElement);
    }

    public static void SwitchToDefault()
    {
        Driver.SwitchTo().DefaultContent();
    }
}