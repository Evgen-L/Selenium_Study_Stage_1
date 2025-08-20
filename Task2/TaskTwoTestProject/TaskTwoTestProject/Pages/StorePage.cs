using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class StorePage : BasePage
{
    private readonly By searchStoreNavBar = By.XPath("//*[@class='store_nav_bg']"); 
    
    protected override By UniqueElement
    {
        get => searchStoreNavBar;
    }
    
    public StorePage(IWebDriver driver) : base(driver)
    {
        
    }
}