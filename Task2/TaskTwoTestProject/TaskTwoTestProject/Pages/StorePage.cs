using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class StorePage : BasePage
{
    private readonly By storeNavBarLocator = By.XPath("//*[@class='store_nav_bg']"); 
    
    protected override By UniqueElement
    {
        get => storeNavBarLocator;
    }
    
    public StorePage(IWebDriver driver) : base(driver)
    {
        
    }
}