using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class BannerForm : BasePage
{
    protected By searchForm = By.XPath("//*[@id='cookiePrefPopup']");
    protected By searchAcceptButton = By.XPath("//*[@id='acceptAllButton']");
    
    protected override By UniqueElement { get; }
    
    public BannerForm(IWebDriver driver) : base(driver) { }
    
    public BannerForm(IWebDriver driver, int waitingTime) : base(driver, waitingTime) { }

    public void WaitAndCloseCookiePopup()
    {
        try
        {
            var popup = _waiter.Until(drv => drv.FindElement(By.Id("cookiePrefPopup")));

            if (popup.Displayed)
            {
                var button = _driver.FindElement(searchAcceptButton);
                button.Click();
            }
            
        }
        catch (WebDriverTimeoutException)
        {
            
        }
        catch (NoSuchElementException)
        {
            
        }
    }

}