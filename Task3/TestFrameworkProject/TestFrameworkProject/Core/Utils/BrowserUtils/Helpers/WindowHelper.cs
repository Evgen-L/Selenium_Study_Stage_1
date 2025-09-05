using OpenQA.Selenium;

namespace TaskTwoTestProject.Utils;

public static class WindowHelper
{
    private static IWebDriver Driver => DriverManager.Instance.GetDriver();
    
    public static string GetCurrentHandle()
    {
        var handle = Driver.CurrentWindowHandle;
        Logger.Debug($"[WINDOW] Current handle: {handle}");
        return Driver.CurrentWindowHandle;
    }
    
    public static void SwitchTo(string handle)
    {
        Logger.Debug($"[WINDOW] Switching to window: {handle}");
        Driver.SwitchTo().Window(handle);
    }
    
    public static void SwitchToLast()
    {
        var lastHandle = Driver.WindowHandles.Last();
        Logger.Debug($"[WINDOW] Switching to last window: {lastHandle}");
        Driver.SwitchTo().Window(Driver.WindowHandles.Last());
    }

    public static bool CurrentUrlContains(string value)
    {
        var contains = Driver.Url.Contains(value);
        Logger.Debug($"[WINDOW] URL {Driver.Url} contains '{value}': {contains}");
        return contains;
    }

    public static void CloseCurrent()
    {
        Logger.Debug("[WINDOW] Closing current window");
        Driver.Close();
    }
}