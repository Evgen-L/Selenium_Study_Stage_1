using OpenQA.Selenium;
using TestFrameworkProject.Core;
using TestFrameworkProject.Core.Elements;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.ProjectDemoQA.Pages;

public class BrowserWindowsPage : BaseForm
{
    private readonly Label _windowsLabel = new(By.XPath("//*[@id='browserWindows']"), "Browser Windows");
    private const string ButtonIdLocator = "//*[@id='{0}']";
    protected override string PageTitle => "Browser Windows Form";
    protected override BaseElement UniqueElement => _windowsLabel;

    public void ClickButtonById(string id)
    {
        var buttonLocator = LocatorsUtility.ConstructXPathLocator(ButtonIdLocator, id);
        
        var button = new Button(buttonLocator, id);
        
        button.Click();
    }
}