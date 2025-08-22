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
    
    public TopSellersFilterPage(IWebDriver driver) : base(driver)
    {
    }
    
    /// <summary>
    /// Тут конечно лучше page классы создать для этих фильтров, хотя от switch все равно не удасться избавиться
    /// </summary>
    /// <param name="filters"></param>
    public void ApplyFilters(List<FilterData> filters)
    {
        foreach (var filter in filters)
        {
            switch (filter.Type)
            {
                case FilterType.Default:
                    ApplyDefaultFilter(filter.Key, filter.Values);
                    break;

                case FilterType.Tag:
                    ApplyTagFilter(filter.Values);
                    break;
            }
        }
    }

    private void ApplyDefaultFilter(string key, List<string> values)
    {
        var block = ExpandBlockIfCollapsed(key);
        
        foreach (var value in values)
        {
            var checkbox = block.FindElement(By.XPath(string.Format(SEARCH_FILTER, value)));
            if (!checkbox.Selected)
            {
                checkbox.Click();
            }
        }
    }

    private void ApplyTagFilter(List<string> values)
    {
        var block = ExpandBlockIfCollapsed("Tag");
        
        var searchInput = block.FindElement(By.XPath(SEARCH_TAG_INPUT));

        foreach (var tag in values)
        {
            searchInput.Clear();
            searchInput.SendKeys(tag);
            
            var result = _waiter.Until(drv =>
                block.FindElement(By.XPath(String.Format(SEARCH_FILTER, tag)))
            );

            result.Click();
        }
        
        searchInput.Clear();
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

}