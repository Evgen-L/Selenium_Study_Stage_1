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
        By buttonLocator = LocatorsUtility.ConstructXPathLocator(
            ButtonByDescriptionLocator,
            descriptionText,
            ButtonText
        );

        Button button = new Button(buttonLocator, $"{descriptionText} Button");
        button.JsActions.Highlight();
        button.Click();
    }
    
    public string GetConfirmResult()
    {
        Label resultLabel = new Label(_confirmResultLocator, "Confirm Result");
        return resultLabel.GetText();
    }
    
    public string GetPromptResult()
    {
        Label resultLabel = new Label(_promptResultLocator, "Prompt Result");
        return resultLabel.GetText();
    }
}