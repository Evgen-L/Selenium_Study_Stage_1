using OpenQA.Selenium;

namespace TaskTwoTestProject.Utils;

public static class Browser
{
    public static AlertFacade Alert => new AlertFacade();
    public static FrameFacade Frame => new FrameFacade();
    public static WindowFacade Window => new WindowFacade();

    public static void GoToUrl(string url)
    {
        DriverManager.Instance.GetDriver().Navigate().GoToUrl(url);
    }
}