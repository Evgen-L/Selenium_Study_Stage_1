using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class SubMenuPage : BasePage
{
    private readonly By searchSubMenuPopup = By.XPath("//*[@id='noteworthy_flyout']//*[@class='popup_body popup_menu_twocol_new']");
    
    public SubMenuPage(IWebDriver driver) : base(driver) { }

    public void ClickSubMenu(string subMenuName)
    {
        IWebElement subMenu = FindElement(By.XPath(
            $"//a[@class='popup_menu_item' and contains(., '{subMenuName}')]"
        ));
        subMenu.Click();
    }

    protected override By UniqueElement => searchSubMenuPopup;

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