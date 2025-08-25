using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class AboutPage : BasePage
{
    protected By usersInOnlineLocator = By.XPath("//*[@class='online_stat' and contains(., 'online')]");
    protected By usersInGameLocator = By.XPath("//*[@class='online_stat' and contains(., 'playing now')]");
    
    protected By storeButtonLocator = By.XPath("//*[@alt='Link to the Steam Homepage']");
    
    protected override By UniqueElement { get => usersInOnlineLocator; }
    
    public AboutPage(IWebDriver driver) : base(driver)
    {
        
    }
    
    public int GetUsersInGame() => ExtractNumber(usersInGameLocator, "playing now");
    public int GetUsersInOnline() => ExtractNumber(usersInOnlineLocator, "online");
    
    private int ExtractNumber(By locator, string textToRemove)
    {
        var element = FindElement(locator);
        string text = element.Text;             
        string numberOnly = text.Replace(textToRemove, "", StringComparison.OrdinalIgnoreCase).Trim();
        return int.Parse(numberOnly.Replace(",", "")); 
    }

    public void ClickStoreButton()
    {
        FindElement(storeButtonLocator).Click();
    }
}