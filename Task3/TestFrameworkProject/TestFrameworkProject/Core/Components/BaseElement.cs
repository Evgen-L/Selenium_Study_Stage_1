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

    public void ScrollToElement()
    {
        PageUtility.ScrollToElement(Driver, Element);
    }
    
    public void HighlightElement(int durationMs = 200)
    {
        IWebElement element = Element;
        var driver = DriverManager.Instance.GetDriver();
        var jsDriver = (IJavaScriptExecutor)driver;

        string highlight = "arguments[0].style.border='3px solid red';";
        string unhighlight = "arguments[0].style.border='';";

        for (int i = 0; i < 2; i++)
        {
            jsDriver.ExecuteScript(highlight, element);
            Thread.Sleep(durationMs);
            jsDriver.ExecuteScript(unhighlight, element);
            Thread.Sleep(durationMs);
        }
    }
}