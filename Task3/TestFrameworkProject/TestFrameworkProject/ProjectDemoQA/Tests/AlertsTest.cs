using TestFrameworkProject.Core.Tests;
using TestFrameworkProject.Core.Utils;
using TestFrameworkProject.Core.Utils.BrowserUtils;
using TestFrameworkProject.ProjectDemoQA.Models.TestData.ElementsData;
using TestFrameworkProject.ProjectDemoQA.Pages;

namespace TestFrameworkProject.ProjectDemoQA.Tests;

public class AlertsTest : BaseDemoQATest
{
    [Test]
    public void VerifyAlerts()
    {
        var testData = TestDataManager.GetTestData();
        var homePage = new HomePage();
        var leftMenu = new LeftMenu();
        var elementsSectionPage = new ElementsSectionPage();
        var alertPage = new AlertPage();

        Assert.That(homePage.IsLoaded(), Is.True, "Home page did not load");
        
        Logger.Step(1, "Clicking 'Alerts, Frame & Windows' card");
        homePage.ClickOnCard(testData.Elements.GetCardName(CardName.AlertsFrameWindows));
        Assert.That(elementsSectionPage.IsLoaded(), Is.True, "Alert section did not load");
        
        Logger.Step(2, "Clicking 'Alerts' in left menu");
        leftMenu.ClickMenuItem(testData.Elements.GetMenuName(MenuName.Alerts));
        Assert.That(alertPage.IsLoaded(), Is.True, "Alert page did not load");
        
        Logger.Step(3, "Clicking 'See Alert' button");
        alertPage.ClickButtonByDescription(testData.Elements.GetButtonName(ButtonName.CallAlert));
        Assert.That(AlertHelper.WaitForAlertPresent(), Is.True, "Alert did not appear");
        
        var alertText = AlertHelper.GetAlertText();
        Assert.That(testData.Messages.AlertNotify, Is.EqualTo(alertText), "Alert text mismatch");
        
        Logger.Step(4, "Accepting alert");
        AlertHelper.AcceptAlert();
        Assert.That(AlertHelper.WaitForAlertPresent(), Is.False, "Alert did not close after Accept");
        
        Logger.Step(5, "Clicking 'Confirm Box' button");
        alertPage.ClickButtonByDescription(testData.Elements.GetButtonName(ButtonName.AppearConfirmBox));
        Assert.That(AlertHelper.WaitForAlertPresent(), Is.True, "Confirm alert did not appear");
        
        alertText = AlertHelper.GetAlertText();
        Assert.That(testData.Messages.AlertConfirm, Is.EqualTo(alertText), "Alert text mismatch");
        
        Logger.Step(6, "Accepting confirm alert");
        AlertHelper.AcceptAlert();
        Assert.Multiple(() =>
        {
            Assert.That(AlertHelper.WaitForAlertPresent(), Is.False, "Confirm alert did not close after Accept");
            Assert.That(alertPage.GetConfirmResult(), Is.EqualTo(testData.Messages.AlertOk), "Confirm result text mismatch");
        });

        Logger.Step(7, "Clicking 'Prompt Box' button");
        alertPage.ClickButtonByDescription(testData.Elements.GetButtonName(ButtonName.AppearPromptBox));
        
        Assert.IsTrue(AlertHelper.WaitForAlertPresent(), "Prompt alert did not appear");
        alertText = AlertHelper.GetAlertText();
        Assert.That(testData.Messages.AlertEnterName, Is.EqualTo(alertText), "Prompt alert text mismatch");
        
        var randomText = RandomUtility.GenerateText(testData.TextParams.CharsNumber);
        Logger.Step(8, $"Sending text to prompt: {randomText}");
        AlertHelper.SendKeysToAlert(randomText);
        
        AlertHelper.AcceptAlert();
        Assert.That(AlertHelper.WaitForAlertPresent(), Is.False, "Prompt alert did not close after Accept");
        
        var expectedResult = string.Format(testData.Messages.AlertYouEntered, randomText);
        Assert.That(alertPage.GetPromptResult(), Is.EqualTo(expectedResult), "Prompt result text mismatch");
    }
}