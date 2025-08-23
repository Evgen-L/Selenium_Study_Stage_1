using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace TaskTwoTestProject.Pages;

public class LoadingThrobber : BasePage
{
    public LoadingThrobber(IWebDriver driver ) : base(driver) { }
    protected override By UniqueElement => By.XPath("//*[@id='search_results_loading']");

    public void WaitForLoading()
    {
        WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));
        
        try
        {
            wait.Until(ExpectedConditions.ElementIsVisible(UniqueElement));
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(UniqueElement));
        }
        catch (WebDriverTimeoutException)
        {
            
        }
    }
}