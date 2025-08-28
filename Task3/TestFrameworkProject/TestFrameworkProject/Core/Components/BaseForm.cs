using System.Collections.ObjectModel;
using OpenQA.Selenium;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Pages;

public abstract class BaseForm
{
    protected IWebDriver Driver => DriverManager.Instance.GetDriver();
    
    //Можно ли было здесь обойтись By локатором или же архитектурно лучше BaseElement
    protected abstract BaseElement UniqueElement { get; }

    /// <summary>
    /// Потенциально не нужные методы, так как теперь реализация есть в элементах, правда FindElements может еще сгодиться
    /// </summary>
    /// <returns></returns>
    /*protected IWebElement FindElement(By by) => Driver.FindElement(by);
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
    }*/
    
    public bool IsLoaded()
    {
        return UniqueElement.IsDisplayed();
    }
}