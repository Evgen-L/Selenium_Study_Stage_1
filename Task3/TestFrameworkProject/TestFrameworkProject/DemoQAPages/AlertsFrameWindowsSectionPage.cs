using OpenQA.Selenium;
using TaskTwoTestProject.Pages;

namespace TestFrameworkProject.DemoQAPages;

public class AlertsFrameWindowsSectionPage : BaseForm
{
    private By _labelLocator = By.XPath("//*[contains(text(), 'Please select an item from left to start practice.')]");
    protected override BaseElement UniqueElement => new Label(_labelLocator, "Alerts Page Description");
    
    public LeftMenu LeftMenu => new();
}