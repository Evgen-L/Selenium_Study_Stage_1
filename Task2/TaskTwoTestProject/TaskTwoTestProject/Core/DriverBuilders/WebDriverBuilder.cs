using OpenQA.Selenium;
using TaskTwoTestProject.Models;

namespace TaskTwoTestProject.Core.DriverBuilders;

public abstract class WebDriverBuilder
{
    protected DriverSettings _settings;
    
    public WebDriverBuilder(DriverSettings settings)
    {
        _settings = settings;
    }

    public abstract IWebDriver Build();
}