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

    public bool IsPlayersLessOnline() => GetUsersInGame() < GetUsersInOnline(); 
    
    private int GetUsersInGame()
    {
        var element = FindElement(searchUsersInGame);
        string text = element.Text;             
        string numberOnly = text.ToLower().Replace("playing now", "").Trim();
        return int.Parse(numberOnly.Replace(",", "")); 
    }
    
    private int GetUsersInOnline()
    {
        var element = FindElement(searchUsersInOnline);
        string text = element.Text;             
        string numberOnly = text.ToLower().Replace("online", "").Trim();
        return int.Parse(numberOnly.Replace(",", "")); 
    }

    public void ClickOnStoreButton()
    {
        FindElement(searchStoreButton).Click();
    }
}