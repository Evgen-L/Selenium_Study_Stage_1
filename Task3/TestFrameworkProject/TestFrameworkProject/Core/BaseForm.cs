using System.Collections.ObjectModel;
using OpenQA.Selenium;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Pages;

public abstract class BaseForm
{
    protected IWebDriver Driver => DriverManager.Instance.GetDriver();
    protected abstract By UniqueElement { get; }

    protected IWebElement FindElement(By by) => Driver.FindElement(by);
    protected ReadOnlyCollection<IWebElement> FindElements(By by) => Driver.FindElements(by);

    protected bool IsElementDisplay(By by)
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
        return IsElementDisplay(UniqueElement);
    }
}