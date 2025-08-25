using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class TopSellersPage : BasePage
{
    private readonly By browseMoreButtonLocator = By.XPath("//*[contains(@class, 'DialogButton')]");
    protected override By UniqueElement => browseMoreButtonLocator;
    
    public TopSellersPage(IWebDriver driver) : base(driver) { }

    public void ScrollToMoreButton()
    {
        ScrollToElement(FindElement(browseMoreButtonLocator));
    }

    public void ClickMoreButton()
    {
        FindElement(browseMoreButtonLocator).Click();
    }

}