using OpenQA.Selenium;
using TestFrameworkProject.Core.Driver;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.Core.Elements;

public abstract class BaseElement
{
    protected By _locator;
    public string Name { get; }

    public BaseElement(By locator, string name)
    {
        _locator = locator;
        Name = name;
    }

    public void Click()
    {
        Logger.Debug($"[TRY CLICK] {GetType().Name}: {Name}");

        try
        {
            DriverManager.Instance.GetDriver().FindElement(_locator).Click();
            LogSuccessClickMade();
        }
        catch (ElementNotInteractableException)
        {
            Logger.Debug($"[FAILED CLICK] {GetType().Name}: {Name} (ElementNotInteractableException) Trying again with scroll to element");
            ScrollToElementWithClick();
            LogSuccessClickMade();
        }
    }

    private void ScrollToElementWithClick()
    {
        JsScriptHelper.ScrollToElement(DriverManager.Instance.GetDriver().FindElement(_locator));
        DriverManager.Instance.GetDriver().FindElement(_locator).Click();
    }

    public string GetText()
    {
        var text = DriverManager.Instance.GetDriver().FindElement(_locator).Text;
        Logger.Debug($"[GET TEXT] {Name} = '{text}'");
        return text;
    }
    
    public bool IsDisplayed()
    {
        try
        {
            var displayed = DriverManager.Instance.GetDriver().FindElement(_locator).Displayed;

            Logger.Debug($"[DISPLAYED ELEMENT] {GetType().Name}: {Name}");

            return displayed;
        }
        catch (NoSuchElementException ex)
        {
            LogNotDisplayElement(ex.GetType().Name);
            
            return false;
        }
        catch (StaleElementReferenceException ex)
        {
            LogNotDisplayElement(ex.GetType().Name);
            
            return false;
        }
    }

    private void LogSuccessClickMade()
    {
        Logger.Debug($"[SUCCESS CLICK] {GetType().Name}: {Name}"); 
    }

    private void LogNotDisplayElement(string errorType)
    {
        Logger.Debug($"[NOT DISPLAYED ELEMENT] {GetType().Name}: {Name} ({errorType})");
    }
}