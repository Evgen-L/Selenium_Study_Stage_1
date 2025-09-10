using TestFrameworkProject.Core.Extensions;
using TestFrameworkProject.Core.Tests;
using TestFrameworkProject.Core.Utils;
using TestFrameworkProject.Core.Utils.BrowserUtils;
using TestFrameworkProject.ProjectDemoQA.Models.TestData;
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

        Assert.That(homePage.WaitForDisplay(), Is.True, "Home page did not load");
        
        Logger.Step(1, "Clicking 'Alerts, Frame & Windows' card");
        homePage.ClickOnCard(CardName.AlertsFrameWindows.GetDescription());
        Assert.That(elementsSectionPage.WaitForDisplay(), Is.True, "Alert section did not load");
        
        Logger.Step(2, "Clicking 'Alerts' in left menu");
        leftMenu.ClickMenuItem(MenuName.Alerts.GetDescription());
        Assert.That(alertPage.WaitForDisplay(), Is.True, "Alert page did not load");
        
        Logger.Step(3, "Clicking 'See Alert' button");
        alertPage.ClickButtonByDescription(ButtonName.CallAlert.GetDescription());
        Assert.That(AlertHelper.WaitForAlertPresent(), Is.True, "Alert did not appear");
        
        var alertText = AlertHelper.GetAlertText();
        Assert.That(alertText, Is.EqualTo(AlertMessage.AlertNotify.GetDescription()), "Alert text mismatch");
        
        Logger.Step(4, "Accepting alert");
        AlertHelper.AcceptAlert();
        Assert.That(AlertHelper.WaitForAlertPresent(), Is.False, "Alert did not close after Accept");
        
        Logger.Step(5, "Clicking 'Confirm Box' button");
        alertPage.ClickButtonByDescription(ButtonName.AppearConfirmBox.GetDescription());
        Assert.That(AlertHelper.WaitForAlertPresent(), Is.True, "Confirm alert did not appear");
        
        alertText = AlertHelper.GetAlertText();
        Assert.That(alertText, Is.EqualTo(AlertMessage.AlertConfirm.GetDescription()), "Alert text mismatch");
        
        Logger.Step(6, "Accepting confirm alert");
        AlertHelper.AcceptAlert();
        Assert.Multiple(() =>
        {
            Assert.That(AlertHelper.WaitForAlertPresent(), Is.False, "Confirm alert did not close after Accept");
            Assert.That(alertPage.GetConfirmResult(), Is.EqualTo(AlertMessage.AlertOk.GetDescription()), "Confirm result text mismatch");
        });

        Logger.Step(7, "Clicking 'Prompt Box' button");
        alertPage.ClickButtonByDescription(ButtonName.AppearPromptBox.GetDescription());
        
        Assert.IsTrue(AlertHelper.WaitForAlertPresent(), "Prompt alert did not appear");
        alertText = AlertHelper.GetAlertText();
        Assert.That(alertText, Is.EqualTo(AlertMessage.AlertEnterName.GetDescription()), "Prompt alert text mismatch");
        
        var randomText = RandomUtility.GenerateText(testData.TextParams.CharsNumber);
        Logger.Step(8, $"Sending text to prompt: {randomText}");
        AlertHelper.SendKeysToAlert(randomText);
        
        AlertHelper.AcceptAlert();
        Assert.That(AlertHelper.WaitForAlertPresent(), Is.False, "Prompt alert did not close after Accept");
        
        var expectedResult = string.Format(AlertMessage.AlertYouEntered.GetDescription(), randomText);
        Assert.That(alertPage.GetPromptResult(), Is.EqualTo(expectedResult), "Prompt result text mismatch");
    }
}