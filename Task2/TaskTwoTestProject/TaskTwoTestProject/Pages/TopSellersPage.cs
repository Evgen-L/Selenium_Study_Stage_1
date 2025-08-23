using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace TaskTwoTestProject.Pages;

public class TopSellersPage : BasePage
{
    private readonly By searchBrowseMoreButton = By.XPath("//*[contains(@class, 'DialogButton')]");
    protected override By UniqueElement => searchBrowseMoreButton;
    
    public TopSellersPage(IWebDriver driver) : base(driver) { }

    public void ScrollToMoreButton()
    {
        ScrollToElement(FindElement(searchBrowseMoreButton));
        // IWebElement button = FindElement(searchBrowseMoreButton);
        // new Actions(_driver).ScrollToElement(button).Perform();
    }

    public void ClickMoreButton()
    {
        FindElement(searchBrowseMoreButton).Click();
    }

}