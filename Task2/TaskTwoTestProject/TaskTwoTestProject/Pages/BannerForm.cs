using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class BannerForm : BasePage
{
    protected By formLocator = By.XPath("//*[@id='cookiePrefPopup']");
    protected By acceptButtonLocator = By.XPath("//*[@id='acceptAllButton']");
    
    protected override By UniqueElement { get; }
    
    public BannerForm(IWebDriver driver) : base(driver) { }
    
    public BannerForm(IWebDriver driver, int waitingTime) : base(driver, waitingTime) { }

    public void WaitAndCloseCookiePopup()
    {
        try
        {
            var form = _waiter.Until(drv => drv.FindElement(formLocator));

            if (form.Displayed)
            {
                var button = _driver.FindElement(acceptButtonLocator);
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