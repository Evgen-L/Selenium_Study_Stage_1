using OpenQA.Selenium;
using TaskTwoTestProject.Models;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Pages;

public class GameProfilePage : BasePage
{
    private readonly By titleLocator = By.XPath("//*[@id='appHubAppName']");
    private readonly By releaseDateLocator = By.XPath("//*[@class='date']");
    private readonly By priceLocator = By.XPath("//*[@class='game_area_purchase_game']//*[@data-price-final]");
    private readonly By discountedPriceLocator = By.XPath("//*[@class='game_area_purchase_game']//*[contains(@class,'discount_final_price')]");
    protected override By UniqueElement => By.XPath("//*[@id='highlight_player_area']");
    
    public GameProfilePage(IWebDriver driver) : base(driver) { }

    public Game GetGame()
    {
        string title = FindElement(titleLocator).Text;

        string releaseDateText = FindElement(releaseDateLocator).Text;

        string priceText;
        
        var discountedPriceEl = _driver.FindElements(discountedPriceLocator).FirstOrDefault();
        if (discountedPriceEl != null)
        {
            priceText = discountedPriceEl.Text;
        }
        else
        {
            var regularPriceEl = FindElement(priceLocator);
            priceText = regularPriceEl.Text;
        }


        return GameParser.Parse(title, releaseDateText, priceText);
    }
}