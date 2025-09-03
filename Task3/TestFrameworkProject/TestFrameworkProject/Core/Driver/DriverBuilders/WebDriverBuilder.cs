using OpenQA.Selenium;
using TaskTwoTestProject.Models;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Core.DriverBuilders;

public abstract class WebDriverBuilder
{
    protected DriverSettings _settings;
    
    public WebDriverBuilder(DriverSettings settings)
    {
        _settings = settings;
    }

    public abstract IWebDriver Build();

    protected void LogBuild()
    {
        Logger.Debug($"[WEBDRIVER_BUILD] Building {GetType().Name}");
    }
}