using System.Collections.ObjectModel;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace TaskTwoTestProject.Pages;

public abstract class BasePage
{
    protected readonly IWebDriver _driver;
    protected readonly WebDriverWait _waiter;
    
    protected abstract By UniqueElement { get; }
    
    private const int WAIT_SECONDS_TIME = 15;

    public BasePage(IWebDriver driver)
    {
        _driver = driver;
        _waiter = new WebDriverWait(_driver, TimeSpan.FromSeconds(WAIT_SECONDS_TIME));
    }
    
    public BasePage(IWebDriver driver, int waitingTime)
    {
        _driver = driver;
        _waiter = new WebDriverWait(_driver, TimeSpan.FromSeconds(waitingTime));
    }
    
    protected IWebElement FindElement(By by) => _driver.FindElement(by);
    protected ReadOnlyCollection<IWebElement> FindElements(By by) => _driver.FindElements(by);

    protected bool IsElementVisible(By by)
    {
        try
        {
            return FindElement(by).Displayed;
        }
        catch
        {
            return false;
        }
    }
    
    public bool IsLoaded()
    {
        return IsElementVisible(UniqueElement);
    }
    
    protected void ScrollToElement(IWebElement element)
    {
        if (element is null) return;
        
        new Actions(_driver)
            .MoveToElement(element)
            .Perform();
    }
}