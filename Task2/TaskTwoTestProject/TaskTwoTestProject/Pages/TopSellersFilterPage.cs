using OpenQA.Selenium;
using TaskTwoTestProject.Models;

namespace TaskTwoTestProject.Pages;

public class TopSellersFilterPage : BasePage
{
    private readonly By searchPageHeader = By.XPath("//*[@class='pageheader full']");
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

        var container = tagLabel.FindElement(By.XPath("./ancestor::*[contains(@class,'tab_filter_control_row')]"));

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
    
    public IReadOnlyCollection<IWebElement> GetAllGames()
    {
        int previousCount = 0;
        int sameCountTries = 0;
        
        IWebElement firstGame = null;

        while (sameCountTries < 2)
        {
            var games = _driver.FindElements(By.CssSelector(".search_result_row"));
            firstGame = games.First();
            var lastGame = games.Last();

            ScrollToElement(lastGame);   
            _loading.WaitForLoading();             

            games = _driver.FindElements(By.CssSelector(".search_result_row"));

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
        return _driver.FindElements(By.CssSelector(".search_result_row"));
    }
}