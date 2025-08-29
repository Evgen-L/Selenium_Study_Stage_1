using OpenQA.Selenium;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Pages;

public abstract class BaseElement
{
    private By _locator;
    private string _name;
    private IWebDriver Driver => DriverManager.Instance.GetDriver();
    protected IWebElement Element => Driver.FindElement(_locator);
    
    public JsActions JsActions { get; }

    public BaseElement(By locator, string name)
    {
        _locator = locator;
        _name = name;
        
        JsActions = new JsActions(() => Element);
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