using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class SubMenuPopup : BasePage
{
    private readonly By subMenuPopupLocator = By.XPath("//*[@id='noteworthy_flyout']//*[@class='popup_body popup_menu_twocol_new']");
    
    private const string SUBMENU_BUTTON_LOCATOR = "//a[@class='popup_menu_item' and contains(., '{0}')]";
    protected override By UniqueElement => subMenuPopupLocator;
    
    public SubMenuPopup(IWebDriver driver) : base(driver) { }

    public void ClickSubMenuButton(string subMenuName)
    {
        IWebElement subMenu = FindElement(By.XPath(string.Format(SUBMENU_BUTTON_LOCATOR, subMenuName)));
        subMenu.Click();
    }


    public bool WaitForDisplayed()
    {
        try
        {
            return _waiter.Until(drv => drv.FindElement(subMenuPopupLocator).Displayed);
        }
        catch
        {
            return false;
        }
    }
}