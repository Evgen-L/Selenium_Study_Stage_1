using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class BrowserWindowsPage : BaseForm
{
    private By _framesContainerLocator = By.XPath("//*[@id='browserWindows']");
    private readonly Container _windowsContainer;
    protected override BaseElement UniqueElement => _windowsContainer;
    private const string  ButtonLocator = "//*[@type='button' and text()='{0}']";

    public BrowserWindowsPage()
    {
        _windowsContainer = new(_framesContainerLocator, "Browser Windows");
    }

    public void ClickOnButton(string label)
    {
        var buttonLocator = LocatorsUtility.ConstructXPathLocator(ButtonLocator, label);
        
        var button = new Button(buttonLocator, label);
        
        button.Click();
    }
}