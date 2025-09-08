using OpenQA.Selenium;
using TestFrameworkProject.Core;
using TestFrameworkProject.Core.Elements;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.ProjectDemoQA.Pages;

public class HomePage : BaseForm
{
    private const string CardLocator = "//*[@class='card-body' and contains(., '{0}')]/..";
    protected override string PageTitle => "Home Page";
    protected override BaseElement UniqueElement => _bannerLabel;
    private readonly Label _bannerLabel = new(By.XPath("//*[@class='home-banner']"), "Home Banner");

    public void ClickOnCard(string cardName)
    {
        Logger.Debug($"[HOME PAGE] Clicking on card: {cardName}");
        var cardButton = new Button(GetCardLocator(cardName), $"{cardName} card");
        cardButton.Click();
    }

    private By GetCardLocator(string cardName)
    {
        return LocatorsUtility.ConstructXPathLocator(CardLocator, cardName);
    }
}