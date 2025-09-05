using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class BrowserWindowsPage : BaseForm
{
    private readonly Label _windowsLabel = new(By.XPath("//*[@id='browserWindows']"), "Browser Windows");
    private const string  ButtonLocator = "//*[@type='button' and text()='{0}']";
    protected override string PageTitle => "Browser Windows Form";
    protected override BaseElement UniqueElement => _windowsLabel;

    public void ClickOnButton(string label)
    {
        var buttonLocator = LocatorsUtility.ConstructXPathLocator(ButtonLocator, label);
        
        var button = new Button(buttonLocator, label);
        
        button.Click();
    }
}