using TaskTwoTestProject.Utils;
using TestFrameworkProject.DemoQAPages;
using TestFrameworkProject.ProjectDemoQA;

namespace TestFrameworkProject.DemoQATests;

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

        Assert.IsTrue(homePage.IsLoaded(), "Home page did not load");
        
        homePage.ClickOnCard(testData.Elements.Cards["alertsFrameWindows"]);
        Assert.IsTrue(elementsSectionPage.IsLoaded(), "Alert section did not load");
        
        leftMenu.ClickMenuItem(testData.Elements.MenuItems["alerts"]);
        Assert.IsTrue(alertPage.IsLoaded(), "Alert page did not load");
        
        alertPage.ClickButtonByDescription(testData.Elements.Buttons["callAlert"]);
        Assert.IsTrue(AlertHelper.IsAlertPresent(), "Alert did not appear");
        
        string alertText = AlertHelper.GetAlertText();
        Assert.That(testData.Messages.AlertNotify, Is.EqualTo(alertText), "Alert text mismatch");
        
        AlertHelper.AcceptAlert();
        Assert.IsFalse(AlertHelper.IsAlertPresent(), "Alert did not close after Accept");
        
        alertPage.ClickButtonByDescription(testData.Elements.Buttons["appearConfirmBox"]);
        Assert.IsTrue(AlertHelper.IsAlertPresent(), "Confirm alert did not appear");
        
        alertText = AlertHelper.GetAlertText();
        Assert.That(testData.Messages.AlertConfirm, Is.EqualTo(alertText), "Alert text mismatch");
        
        AlertHelper.AcceptAlert();
        Assert.IsFalse(AlertHelper.IsAlertPresent(), "Confirm alert did not close after Accept");
        
        Assert.That(alertPage.GetConfirmResult(), Is.EqualTo(testData.Messages.AlertOk), "Confirm result text mismatch");
        
        alertPage.ClickButtonByDescription(testData.Elements.Buttons["appearPromptBox"]);
        
        Assert.IsTrue(AlertHelper.IsAlertPresent(), "Prompt alert did not appear");
        alertText = AlertHelper.GetAlertText();
        Assert.That(testData.Messages.AlertEnterName, Is.EqualTo(alertText), "Prompt alert text mismatch");
        
        var randomText = RandomUtility.GenerateText(testData.TextParams.CharsNumber);
        AlertHelper.SendKeysToAlert(randomText);
        
        AlertHelper.AcceptAlert();
        Assert.IsFalse(AlertHelper.IsAlertPresent(), "Prompt alert did not close after Accept");
        
        var expectedResult = string.Format(testData.Messages.AlertYouEntered, randomText);
        Assert.That(alertPage.GetPromptResult(), Is.EqualTo(expectedResult), "Prompt result text mismatch");
    }
}