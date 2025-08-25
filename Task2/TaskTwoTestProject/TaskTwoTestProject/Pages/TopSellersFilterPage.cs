using System.Text.RegularExpressions;
using OpenQA.Selenium;
using TaskTwoTestProject.Models;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Pages;

public class TopSellersFilterPage : BasePage
{
    private readonly By pageHeaderLocator = By.XPath("//*[@class='pageheader full']");
    private readonly By resultMatchesTitleLocator = By.XPath("//*[contains(@class,'search_results_count')]");
    private readonly By warningResultMatchesTitleLocator = By.XPath("//*[@id='search_results_filtered_warning_persistent']");
    private readonly By resultMatchesElementLocator = By.XPath("//*[contains(@class,'search_result_row')]");
    private readonly By checkboxContainerLocator = By.XPath("./ancestor::*[contains(@class,'tab_filter_control_row')] ");

    #region Game Locators

    private readonly By gameTitleLocator = By.XPath(".//*[@class='title']");
    private readonly By gameReleaseDateLocator = By.XPath(".//*[contains(@class,'search_released')]");
    private readonly By gamePriceLocator = By.XPath(".//*[contains(@class,'search_price') or contains(@class,'discount_final_price')]");
    private readonly By gameDiscountedPriceLocator = By.XPath(".//*[contains(@class,'discount_final_price')]");

    #endregion
    

    protected override By UniqueElement => pageHeaderLocator;

    private const string FILTER_BLOCK_LOCATOR = "//*[contains(@class,'search_collapse_block') and contains(., '{0}')]";
    private const string FILTER_LOCATOR = "//*[@class = 'tab_filter_control_row ']//*[@class='tab_filter_control_label' and normalize-space(text()) = '{0}']";  
    private const string TAG_INPUT_LOCATOR = "//input[@id='TagSuggest']";

    private LoadingThrobber _loading;
    
    public TopSellersFilterPage(IWebDriver driver) : base(driver)
    {
        _loading = new LoadingThrobber(driver);
    }
    
    public bool ApplyFilterValue(FilterData filter, string value)
    {
        switch (filter.Type)
        {
            case FilterType.Default:
                return ApplyDefaultFilterValue(filter.Key, value);

            case FilterType.Tag:
                return ApplyTagFilterValue(value);
        }

        return false;
    }
    
    private bool ApplyDefaultFilterValue(string key, string value)
    {
        var block = ExpandBlockIfCollapsed(key);
        
        var checkboxLabel = block.FindElement(By.XPath(string.Format(FILTER_LOCATOR, value)));
        
        var container = checkboxLabel.FindElement(By.XPath("./ancestor::*[contains(@class,'tab_filter_control_row')]"));
        
        if (!container.GetAttribute("class").Contains("checked"))
        {
            checkboxLabel.Click();
        }
        
        return container.GetAttribute("class").Contains("checked");
    }
    
    
    private bool ApplyTagFilterValue(string value)
    {
        var block = ExpandBlockIfCollapsed("Tag");
        
        var input = block.FindElement(By.XPath(TAG_INPUT_LOCATOR));

        input.Clear();
        input.SendKeys(value);
            
        var tagLabel = _waiter.Until(drv =>
            block.FindElement(By.XPath(String.Format(FILTER_LOCATOR, value)))
        );

        var container = tagLabel.FindElement(checkboxContainerLocator);

        if (!container.GetAttribute("class").Contains("checked"))
        {
            tagLabel.Click();
        }
        
        input.Clear();
        
        return container.GetAttribute("class").Contains("checked");
    }
    
    private IWebElement ExpandBlockIfCollapsed(string key)
    {
        string locator = string.Format(FILTER_BLOCK_LOCATOR, key);
        IWebElement block = FindElement(By.XPath(locator));
        
        string? attribute = block.GetAttribute("class");
        if (attribute != null && attribute.Contains("collapsed"))
        {
            block.Click();
            
            _waiter.Until(d => !block.GetAttribute("class").Contains("collapsed"));
        }

        return block;
    }
    
    public int GetGameCardsNum()
    {
        int previousCount = 0;
        int sameCountTries = 0;
        
        IWebElement firstGame = null;

        while (sameCountTries < 2)
        {
            var games = _driver.FindElements(resultMatchesElementLocator);
            firstGame = games.First();
            var lastGame = games.Last();

            ScrollToElement(lastGame);   
            _loading.WaitForLoading();             

            games = _driver.FindElements(resultMatchesElementLocator);

            if (games.Count > previousCount)
            {
                previousCount = games.Count;
                sameCountTries = 0;
            }
            else
            {
                sameCountTries++;
            }
        }

        ScrollToElement(firstGame);
        return _driver.FindElements(resultMatchesElementLocator).Count;
    }
    
    public int GetResultsCount()
    {
        var countElement = _driver.FindElements(resultMatchesTitleLocator).FirstOrDefault();

        if (countElement == null)
            countElement = FindElement(warningResultMatchesTitleLocator);
        
        string countText = countElement.Text;
        var match = Regex.Match(countText, @"(\d+)\s+[a-z]+");
        if (match.Success)
            return int.Parse(match.Groups[1].Value);

        throw new Exception("Cannot find match results");
    }

    public Game GetFirstResultGame()
    {
        var firstGameElement = _driver.FindElements(resultMatchesElementLocator).First();

        string title = firstGameElement.FindElement(gameTitleLocator).Text;

        string releaseDateText = firstGameElement.FindElement(gameReleaseDateLocator).Text;

        string priceText;
        
        var discountedPriceEl = firstGameElement.FindElements(gameDiscountedPriceLocator).FirstOrDefault();
        if (discountedPriceEl != null)
        {
            priceText = discountedPriceEl.Text;
        }
        else
        {
            var regularPriceEl = firstGameElement.FindElement(gamePriceLocator);
            priceText = regularPriceEl.Text;
        }


        return GameParser.Parse(title, releaseDateText, priceText);
    }

    public void ClickFirstGame()
    {
        _driver.FindElements(resultMatchesElementLocator).First().Click();
    }
}