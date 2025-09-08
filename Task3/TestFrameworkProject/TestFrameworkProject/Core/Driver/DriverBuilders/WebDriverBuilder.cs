using OpenQA.Selenium;
using TestFrameworkProject.Core.Models;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.Core.Driver.DriverBuilders;

public abstract class WebDriverBuilder
{
    public abstract IWebDriver Build(DriverSettings settings);

    protected void LogBuild()
    {
        Logger.Debug($"[WEBDRIVER_BUILD] Building {GetType().Name}");
    }
}