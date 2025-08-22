using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace TaskTwoTestProject.Pages;

public class HomePage : BasePage
{
    private readonly By searchStoreNavBar = By.XPath("//*[@class='store_nav_bg']"); 
    
    private readonly By searchAboutButton = By.XPath("//*[@class='supernav_container']//a[contains(@href, 'about')]");
    protected override By UniqueElement => searchStoreNavBar;
    
    public SubMenuPage SubMenuPage => new SubMenuPage(_driver);

    public HomePage(IWebDriver driver) : base(driver)
    {
        
    }

    public void ClickAbout()
    {
        FindElement(searchAboutButton).Click();
    }

    public void HoverOnMenuButton(string buttonName)
    {
        IWebElement button = FindElement(By.XPath($"//a[@class='pulldown_desktop' and contains(., '{buttonName}')]"));
        
        new Actions(_driver).MoveToElement(button).Perform();
    }
}