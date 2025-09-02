using OpenQA.Selenium;

namespace TaskTwoTestProject.Utils;

public static class WindowHelper
{
    private static IWebDriver Driver => DriverManager.Instance.GetDriver();
    
    public static string GetCurrentHandle()
    {
        return Driver.CurrentWindowHandle;
    }
    
    public static void SwitchTo(string handle)
    {
        Driver.SwitchTo().Window(handle);
    }
    
    public static void SwitchToLast()
    {
        Driver.SwitchTo().Window(Driver.WindowHandles.Last());
    }

    public static bool CurrentUrlContains(string value)
    {
        return Driver.Url.Contains(value);
    }

    public static void CloseCurrent()
    {
        Driver.Close();
    }
}