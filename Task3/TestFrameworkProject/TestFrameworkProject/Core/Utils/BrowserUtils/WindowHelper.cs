using TestFrameworkProject.Core.Driver;

namespace TestFrameworkProject.Core.Utils.BrowserUtils;

public static class WindowHelper
{
    public static string GetCurrentHandle()
    {
        var handle = DriverManager.Instance.GetDriver().CurrentWindowHandle;
        Logger.Debug($"[WINDOW] Current handle: {handle}");
        return DriverManager.Instance.GetDriver().CurrentWindowHandle;
    }
    
    public static void SwitchTo(string handle)
    {
        Logger.Debug($"[WINDOW] Switching to window: {handle}");
        DriverManager.Instance.GetDriver().SwitchTo().Window(handle);
    }
    
    public static void SwitchToLast()
    {
        var lastHandle = DriverManager.Instance.GetDriver().WindowHandles.Last();
        Logger.Debug($"[WINDOW] Switching to last window: {lastHandle}");
        DriverManager.Instance.GetDriver().SwitchTo().Window(DriverManager.Instance.GetDriver().WindowHandles.Last());
    }

    public static bool CurrentUrlContains(string value)
    {
        var contains = DriverManager.Instance.GetDriver().Url.Contains(value);
        Logger.Debug($"[WINDOW] URL {DriverManager.Instance.GetDriver().Url} contains '{value}': {contains}");
        return contains;
    }

    public static void CloseCurrent()
    {
        Logger.Debug("[WINDOW] Closing current window");
        DriverManager.Instance.GetDriver().Close();
    }
}