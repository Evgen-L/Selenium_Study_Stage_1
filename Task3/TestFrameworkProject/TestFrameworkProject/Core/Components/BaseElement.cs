using OpenQA.Selenium;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Pages;

public abstract class BaseElement
{
    private By _locator;
    private string _name;
    protected IWebDriver Driver => DriverManager.Instance.GetDriver();
    protected IWebElement Element => Driver.FindElement(_locator);

    public BaseElement(By locator, string name)
    {
        _locator = locator;
        _name = name;
    }

    public virtual void Click() => Element.Click();
    
    public string GetText() => Element.Text;
    
    public bool IsDisplayed()
    {
        try
        {
            return Element.Displayed;
        }
        catch (NoSuchElementException)
        {
            return false;
        }
    }
}