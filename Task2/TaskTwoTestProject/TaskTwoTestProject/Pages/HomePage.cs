using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class HomePage : BasePage
{
    private readonly By searchAboutButton = By.XPath("//*[@class='mainmenu_contents_items']//a[contains(@href, 'about')]");
    
    public HomePage(IWebDriver driver) : base(driver)
    {
        
    }

    public void ClickAbout()
    {
        FindElement(searchAboutButton).Click();
    }
}