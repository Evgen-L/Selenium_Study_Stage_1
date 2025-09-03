using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class HomePage : BaseForm
{
    private By _bannerLocator = By.XPath("//*[@class='home-banner']");
    
    private const string CardLocator = "//*[@class='card-body' and contains(., '{0}')]/..";

    protected override BaseElement UniqueElement => _bannerElement;
    
    private Container _bannerElement => new(_bannerLocator, "");

    public void ClickOnCard(string cardName)
    {
        Logger.Debug($"[HOME PAGE] Clicking on card: {cardName}");
        var cardButton = new Button(GetCardLocator(cardName), $"{cardName} card");
        cardButton.JsActions.ScrollToElement();
        cardButton.Click();
    }

    private By GetCardLocator(string cardName)
    {
        return LocatorsUtility.ConstructXPathLocator(CardLocator, cardName);
    }
}