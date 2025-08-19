using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class HomePage : BasePage
{
    private readonly By searchStoreNavBar = By.XPath("//*[@class='store_nav_bg']"); 
    
    private readonly By searchAboutButton = By.XPath("//*[@class='mainmenu_contents_items']//a[contains(@href, 'about')]");
    protected override By UniqueElement
    {
        get => searchStoreNavBar;
    }
    
    public HomePage(IWebDriver driver) : base(driver)
    {
        
    }

    public void ClickAbout()
    {
        FindElement(searchAboutButton).Click();
    }
}