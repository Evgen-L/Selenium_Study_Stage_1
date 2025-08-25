using System.Text.RegularExpressions;
using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class AboutPage : BasePage
{
    protected By usersInOnlineLocator = By.XPath("//*[@class='online_stat' and contains(., 'online')]");
    protected By usersInGameLocator = By.XPath("//*[@class='online_stat' and contains(., 'playing now')]");
    
    protected By storeButtonLocator = By.XPath("//*[@alt='Link to the Steam Homepage']");
    
    protected override By UniqueElement => usersInOnlineLocator;
    
    public AboutPage(IWebDriver driver) : base(driver) { }
    
    public int GetUsersInGame() => ExtractNumber(usersInGameLocator);
    public int GetUsersInOnline() => ExtractNumber(usersInOnlineLocator);
    
    private int ExtractNumber(By locator)
    {
        var element = FindElement(locator);
        string text = element.Text;
        
        var match = Regex.Match(text, @"([\d,]+)");

        string numberOnly = match.Groups[1].Value.Replace(",", "");
        return int.Parse(numberOnly);
    }

    public void ClickStoreButton()
    {
        FindElement(storeButtonLocator).Click();
    }
}