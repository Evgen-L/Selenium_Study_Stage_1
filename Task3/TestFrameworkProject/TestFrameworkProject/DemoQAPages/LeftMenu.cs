using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class LeftMenu : BaseForm
{
    private By _menuLocator = By.XPath("//*[@class='left-pannel']");
    private Container MenuContainer => new Container(_menuLocator, "Left Menu");
    
    private const string MenuItemLocator ="//*[@class='btn btn-light ' and contains(., '{0}')]";
    protected override BaseElement UniqueElement => MenuContainer;
    
    public void ClickMenuItem(string label)
    {
        By menuItemLocator = LocatorsUtility.ConstructXPathLocator(MenuItemLocator, label);
        Button menuItem = new Button(menuItemLocator, label);
        
        menuItem.JsActions.ScrollToElement();
        
        menuItem.Click();
    }
}