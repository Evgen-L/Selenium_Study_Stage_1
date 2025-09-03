using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class AlertPage : BaseForm
{
    private By _alertContainerLocator = By.XPath("//*[@id='javascriptAlertsWrapper']");
    private By _confirmResultLocator = By.XPath("//*[@id='confirmResult']");
    private By _promptResultLocator = By.XPath("//*[@id='promptResult']");
    private Container AlertContainer => new Container(_alertContainerLocator, "Alert Container");
    
    private const string ButtonText = "Click me";
    private static readonly string ButtonByDescriptionLocator = "//*[contains(., '{0}')]/../following-sibling::*//button[text()='{1}']";

    protected override BaseElement UniqueElement => AlertContainer;

    public void ClickButtonByDescription(string descriptionText)
    {
        Logger.Debug($"[ALERT PAGE] Clicking button for: {descriptionText}");
        var buttonLocator = LocatorsUtility.ConstructXPathLocator(ButtonByDescriptionLocator, descriptionText, ButtonText);
        var button = new Button(buttonLocator, $"{descriptionText} Button");
        button.Click();
    }

    public string GetConfirmResult()
    {
        var resultLabel = new Label(_confirmResultLocator, "Confirm Result");
        var text = resultLabel.GetText();
        Logger.Debug($"[ALERT PAGE] Confirm result: '{text}'");
        return text;
    }

    public string GetPromptResult()
    {
        var resultLabel = new Label(_promptResultLocator, "Prompt Result");
        var text = resultLabel.GetText();
        Logger.Debug($"[ALERT PAGE] Prompt result: '{text}'");
        return text;
    }
}