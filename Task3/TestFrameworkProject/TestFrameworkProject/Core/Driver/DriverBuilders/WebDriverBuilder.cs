using OpenQA.Selenium;
using TaskTwoTestProject.Models;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Core.DriverBuilders;

public abstract class WebDriverBuilder
{
    public abstract IWebDriver Build(DriverSettings settings);

    protected void LogBuild()
    {
        Logger.Debug($"[WEBDRIVER_BUILD] Building {GetType().Name}");
    }
}