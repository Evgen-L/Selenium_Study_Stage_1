using System.Text.RegularExpressions;
using OpenQA.Selenium;
using TaskTwoTestProject.Models;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Pages;

public class TopSellersFilterPage : BasePage
{
    private readonly By searchPageHeader = By.XPath("//*[@class='pageheader full']");
    private readonly By searchResultMatchesTitle = By.XPath("//*[contains(@class,'search_results_count')]");
    private readonly By searchWarningResultMatchesTitle = By.XPath("//*[@id='search_results_filtered_warning_persistent']");
    private readonly By searchResultMatchesElement = By.XPath("//*[contains(@class,'search_result_row')]");
    private readonly By searchCheckboxContainer = By.XPath("./ancestor::*[contains(@class,'tab_filter_control_row')] ");

    #region Game Locators

    private readonly By searchGameTitle = By.XPath(".//*[@class='title']");
    private readonly By searchGameReleaseDate = By.XPath(".//*[contains(@class,'search_released')]");
    private readonly By searchGamePrice = By.XPath(".//*[contains(@class,'search_price') or contains(@class,'discount_final_price')]");
    private readonly By searchGameDiscountedPrice = By.XPath(".//*[contains(@class,'discount_final_price')]");

    #endregion
    

    protected override By UniqueElement => searchPageHeader;

    private const string SEARCH_FILTER_BLOCK = "//*[contains(@class,'search_collapse_block') and contains(., '{0}')]";
    private const string SEARCH_FILTER = "//*[@class = 'tab_filter_control_row ']//*[@class='tab_filter_control_label' and normalize-space(text()) = '{0}']";  
    private const string SEARCH_TAG_INPUT = "//input[@id='TagSuggest']";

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
        
        var checkboxLabel = block.FindElement(By.XPath(string.Format(SEARCH_FILTER, value)));
        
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
        
        var searchInput = block.FindElement(By.XPath(SEARCH_TAG_INPUT));

        searchInput.Clear();
        searchInput.SendKeys(value);
            
        var tagLabel = _waiter.Until(drv =>
            block.FindElement(By.XPath(String.Format(SEARCH_FILTER, value)))
        );

        var container = tagLabel.FindElement(searchCheckboxContainer);

        if (!container.GetAttribute("class").Contains("checked"))
        {
            tagLabel.Click();
        }
        
        searchInput.Clear();
        
        return container.GetAttribute("class").Contains("checked");
    }
    
    private IWebElement ExpandBlockIfCollapsed(string key)
    {
        string locator = string.Format(SEARCH_FILTER_BLOCK, key);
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
            var games = _driver.FindElements(searchResultMatchesElement);
            firstGame = games.First();
            var lastGame = games.Last();

            ScrollToElement(lastGame);   
            _loading.WaitForLoading();             

            games = _driver.FindElements(searchResultMatchesElement);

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
        return _driver.FindElements(searchResultMatchesElement).Count;
    }
    
    public int GetResultsCount()
    {
        var countElement = _driver.FindElements(searchResultMatchesTitle).FirstOrDefault();

        if (countElement == null)
            countElement = FindElement(searchWarningResultMatchesTitle);
        
        string countText = countElement.Text;
        var match = Regex.Match(countText, @"(\d+)\s+[a-z]+");
        if (match.Success)
            return int.Parse(match.Groups[1].Value);

        throw new Exception("Cannot find match results");
    }

    public Game GetFirstResultGame()
    {
        var firstGameElement = _driver.FindElements(searchResultMatchesElement).First();

        string title = firstGameElement.FindElement(searchGameTitle).Text;

        string releaseDateText = firstGameElement.FindElement(searchGameReleaseDate).Text;
        DateTime releaseDate = DateTime.TryParse(releaseDateText, out var parsedDate) ? parsedDate : DateTime.MinValue;

        string priceText;
        
        var discountedPriceEl = firstGameElement.FindElements(searchGameDiscountedPrice).FirstOrDefault();
        if (discountedPriceEl != null)
        {
            priceText = discountedPriceEl.Text;
        }
        else
        {
            var regularPriceEl = firstGameElement.FindElement(searchGamePrice);
            priceText = regularPriceEl.Text;
        }

        var (price, currency) = PriceParser.ParsePrice(priceText);


        return new Game(title, releaseDate, price, currency);
    }
}