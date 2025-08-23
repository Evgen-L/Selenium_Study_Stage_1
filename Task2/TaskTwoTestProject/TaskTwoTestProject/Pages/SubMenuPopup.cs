using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class SubMenuPopup : BasePage
{
    private readonly By searchSubMenuPopup = By.XPath("//*[@id='noteworthy_flyout']//*[@class='popup_body popup_menu_twocol_new']");
    
    private const string SEARCH_SUBMENU_BUTTON = "//a[@class='popup_menu_item' and contains(., '{0}')]";
    protected override By UniqueElement => searchSubMenuPopup;
    
    public SubMenuPopup(IWebDriver driver) : base(driver) { }

    public void ClickSubMenuButton(string subMenuName)
    {
        IWebElement subMenu = FindElement(By.XPath(string.Format(SEARCH_SUBMENU_BUTTON, subMenuName)));
        subMenu.Click();
    }


    public bool WaitForDisplayed()
    {
        try
        {
            return _waiter.Until(drv => drv.FindElement(searchSubMenuPopup).Displayed);
        }
        catch
        {
            return false;
        }
    }
}