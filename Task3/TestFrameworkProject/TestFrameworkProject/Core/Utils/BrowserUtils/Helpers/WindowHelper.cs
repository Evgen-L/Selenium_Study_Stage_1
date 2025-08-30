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
    
    public static void SwitchToNext()
    {
        string currentHandle = Driver.CurrentWindowHandle;
        string? nextHandle = Driver.WindowHandles.FirstOrDefault(handle => handle != currentHandle);
        if (nextHandle == null)
            throw new NoSuchWindowException("Can't switch to next window");
        
        Driver.SwitchTo().Window(nextHandle);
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