using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class BrowserWindowsPage : BaseForm
{
    private By _framesContainerLocator = By.XPath("//*[@id='browserWindows']");
    private Container WindowsContainer => new Container(_framesContainerLocator, "Browser Windows");
    protected override BaseElement UniqueElement => WindowsContainer;
    private const string  ButtonLocator = "//*[@type='button' and text()='{0}']";

    public void ClickOn(string label)
    {
        Logger.Debug($"[BROWSER WINDOWS] Clicking button: {label}");
        var buttonLocator = LocatorsUtility.ConstructXPathLocator(ButtonLocator, label);
        
        var button = new Button(buttonLocator, label);
        
        button.Click();
    }
}