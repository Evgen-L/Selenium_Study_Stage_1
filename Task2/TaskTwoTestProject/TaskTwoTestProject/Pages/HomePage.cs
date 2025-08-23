using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace TaskTwoTestProject.Pages;

public class HomePage : BasePage
{
    private readonly By searchStoreNavBar = By.XPath("//*[@class='store_nav_bg']"); 
    
    private readonly By searchAboutButton = By.XPath("//*[@class='supernav_container']//a[contains(@href, 'about')]");
    protected override By UniqueElement => searchStoreNavBar;
    
    private const string SEARCH_MENU_BUTTON = "//a[@class='pulldown_desktop' and normalize-space(text())='{0}']";
    
    public SubMenuPopup SubMenuPopup => new SubMenuPopup(_driver);

    public HomePage(IWebDriver driver) : base(driver)
    {
        
    }

    public void ClickAbout()
    {
        FindElement(searchAboutButton).Click();
    }

    public void HoverOnMenuButton(string buttonName)
    {
        IWebElement button = FindElement(By.XPath(string.Format(SEARCH_MENU_BUTTON, buttonName)));
        
        new Actions(_driver).MoveToElement(button).Perform();
    }
}