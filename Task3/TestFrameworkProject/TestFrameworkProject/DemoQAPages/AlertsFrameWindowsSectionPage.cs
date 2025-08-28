using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class AlertsFrameWindowsSectionPage : BaseForm
{
    private const string MenuItemLocator ="//*[@class='btn btn-light ' and contains(., '{0}')]";
    
    private By _labelLocator = By.XPath("//*[contains(text(), 'Please select an item from left to start practice.')]");
    protected override BaseElement UniqueElement => new Label(_labelLocator, "Alerts Page Description");

    public void ClickMenuItem(string label)
    {
        By menuItemLocator = LocatorsUtility.ConstructXPathLocator(MenuItemLocator, label);
        Button menuItem = new Button(menuItemLocator, label);
        
        menuItem.ScrollToElement();
        
        menuItem.Click();
    }
}