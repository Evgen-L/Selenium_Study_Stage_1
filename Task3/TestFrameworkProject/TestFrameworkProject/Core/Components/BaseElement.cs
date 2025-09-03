using OpenQA.Selenium;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Pages;

public abstract class BaseElement
{
    private By _locator;
    private IWebDriver Driver => DriverManager.Instance.GetDriver();
    protected IWebElement Element => Driver.FindElement(_locator);
    
    public string Name { get; }

    public JsActions JsActions { get; }

    public BaseElement(By locator, string name)
    {
        _locator = locator;
        Name = name;
        
        JsActions = new JsActions(() => Element);
    }

    public virtual void Click()
    {
        Logger.Debug($"[CLICK] {GetType().Name}: {Name}");
        Element.Click();
    }
    
    public string GetText()
    {
        var text = Element.Text;
        Logger.Debug($"[GET TEXT] {Name} = '{text}'");
        return text;
    }
    
    public bool IsDisplayed()
    {
        try
        {
            var displayed = Element.Displayed;

            Logger.Debug($"[DISPLAYED] {GetType().Name}: {Name}");

            return displayed;
        }
        catch (NoSuchElementException ex)
        {
            Logger.Debug($"[NOT DISPLAYED] {GetType().Name}: {Name}");
            
            return false;
        }
    }
}