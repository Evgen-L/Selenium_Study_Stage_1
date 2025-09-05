using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class HomePage : BaseForm
{
    private readonly By _bannerLocator = By.XPath("//*[@class='home-banner']");
    
    private const string CardLocator = "//*[@class='card-body' and contains(., '{0}')]/..";

    protected override BaseElement UniqueElement => _bannerElement;

    private readonly Container _bannerElement;

    public HomePage()
    {
        _bannerElement = new(_bannerLocator, "Home Banner");
    }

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