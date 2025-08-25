using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace TaskTwoTestProject.Pages;

public class HomePage : BasePage
{
    private readonly By storeNavBarLocator = By.XPath("//*[@class='store_nav_bg']"); 
    
    private readonly By aboutButtonLocator = By.XPath("//*[@class='supernav_container']//a[contains(@href, 'about')]");
    protected override By UniqueElement => storeNavBarLocator;
    
    private const string MENU_BUTTON_LOCATOR = "//a[@class='pulldown_desktop' and normalize-space(text())='{0}']";
    
    public SubMenuPopup SubMenuPopup => new SubMenuPopup(_driver);

    public HomePage(IWebDriver driver) : base(driver)
    {
        
    }

    public void ClickAbout()
    {
        FindElement(aboutButtonLocator).Click();
    }

    public void HoverOnMenuButton(string buttonName)
    {
        IWebElement button = FindElement(By.XPath(string.Format(MENU_BUTTON_LOCATOR, buttonName)));
        
        new Actions(_driver).MoveToElement(button).Perform();
    }
}