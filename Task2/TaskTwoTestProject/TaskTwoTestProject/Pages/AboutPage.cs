using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class AboutPage : BasePage
{
    protected By searchUsersInOnline = By.XPath("//*[@class='online_stat' and contains(., 'в сети')]");
    protected By searchUsersInGame = By.XPath("//*[@class='online_stat' and contains(., 'в игре')]");
    
    protected override By UniqueElement { get => searchUsersInOnline; }
    
    public AboutPage(IWebDriver driver) : base(driver)
    {
        
    }

    public bool IsPlayersLessOnline() => GetUsersInGame() < GetUsersInOnline(); 
    
    private int GetUsersInGame()
    {
        var element = FindElement(searchUsersInOnline);
        string text = element.Text;             
        string numberOnly = text.ToLower().Replace("в сети", "").Trim();
        return int.Parse(numberOnly.Replace(",", "")); 
    }
    
    private int GetUsersInOnline()
    {
        var element = FindElement(searchUsersInOnline);
        string text = element.Text;             
        string numberOnly = text.ToLower().Replace("в сети", "").Trim();
        return int.Parse(numberOnly.Replace(",", "")); 
    }
}