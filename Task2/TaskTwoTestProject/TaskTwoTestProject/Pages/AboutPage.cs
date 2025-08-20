using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class AboutPage : BasePage
{
    protected By searchUsersInOnline = By.XPath("//*[@class='online_stat' and contains(., 'online')]");
    protected By searchUsersInGame = By.XPath("//*[@class='online_stat' and contains(., 'playing now')]");
    
    protected By searchStoreButton = By.XPath("//*[@alt='Link to the Steam Homepage']");
    
    protected override By UniqueElement { get => searchUsersInOnline; }
    
    public AboutPage(IWebDriver driver) : base(driver)
    {
        
    }
    
    public int GetUsersInGame() => ExtractNumber(searchUsersInGame, "playing now");
    public int GetUsersInOnline() => ExtractNumber(searchUsersInOnline, "online");
    
    private int ExtractNumber(By locator, string textToRemove)
    {
        var element = FindElement(locator);
        string text = element.Text;             
        string numberOnly = text.Replace(textToRemove, "", StringComparison.OrdinalIgnoreCase).Trim();
        return int.Parse(numberOnly.Replace(",", "")); 
    }

    public void ClickOnStoreButton()
    {
        FindElement(searchStoreButton).Click();
    }
}