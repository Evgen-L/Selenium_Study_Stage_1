using OpenQA.Selenium;
using TestFrameworkProject.Core;
using TestFrameworkProject.Core.Elements;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.ProjectDemoQA.Pages;

public class AlertPage : BaseForm
{
    private By _confirmResultLocator = By.XPath("//*[@id='confirmResult']");
    private By _promptResultLocator = By.XPath("//*[@id='promptResult']");
    private readonly Label _alertLabel = new(By.XPath("//*[@id='javascriptAlertsWrapper']"), "Alerts");
    private const string ButtonText = "Click me";
    private static readonly string ButtonByDescriptionLocator = "//*[contains(., '{0}')]/../following-sibling::*//button[text()='{1}']";
    protected override string PageTitle => "Alert Form";
    protected override BaseElement UniqueElement => _alertLabel;

    public void ClickButtonByDescription(string descriptionText)
    {
        var buttonLocator = LocatorsUtility.ConstructXPathLocator(ButtonByDescriptionLocator, descriptionText, ButtonText);
        var button = new Button(buttonLocator, $"{descriptionText}");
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