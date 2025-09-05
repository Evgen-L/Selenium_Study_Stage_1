using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class AlertPage : BaseForm
{
    private By _alertContainerLocator = By.XPath("//*[@id='javascriptAlertsWrapper']");
    private By _confirmResultLocator = By.XPath("//*[@id='confirmResult']");
    private By _promptResultLocator = By.XPath("//*[@id='promptResult']");
    private readonly Container _alertContainer;
    
    private const string ButtonText = "Click me";
    private static readonly string ButtonByDescriptionLocator = "//*[contains(., '{0}')]/../following-sibling::*//button[text()='{1}']";

    protected override BaseElement UniqueElement => _alertContainer;

    public AlertPage()
    {
        _alertContainer = new(_alertContainerLocator, "Alert Container");
    }

    public void ClickButtonByDescription(string descriptionText)
    {
        var buttonLocator = LocatorsUtility.ConstructXPathLocator(ButtonByDescriptionLocator, descriptionText, ButtonText);
        var button = new Button(buttonLocator, $"{descriptionText} Button");
        button.Click();
    }

    public string GetConfirmResult()
    {
        var resultLabel = new Label(_confirmResultLocator, "Confirm Result");
        var text = resultLabel.GetText();
        return text;
    }

    public string GetPromptResult()
    {
        var resultLabel = new Label(_promptResultLocator, "Prompt Result");
        var text = resultLabel.GetText();
        return text;
    }
}