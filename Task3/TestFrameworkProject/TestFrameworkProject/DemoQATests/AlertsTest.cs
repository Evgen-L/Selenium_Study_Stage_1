using TaskTwoTestProject.Utils;
using TestFrameworkProject.DemoQAPages;

namespace TestFrameworkProject.DemoQATests;

public class AlertsTest : BaseDemoQATest
{
    [Test]
    public void VerifyAlerts()
    {
        var homePage = new HomePage();
        var alertsFrameWindowsSectionPage = new AlertsFrameWindowsSectionPage();
        var alertPage = new AlertPage();

        string alertText;
        
        Assert.IsTrue(homePage.IsLoaded(), "Home page did not load");
        
        homePage.ClickOnCard("Alerts, Frame & Windows");
        Assert.IsTrue(alertsFrameWindowsSectionPage.IsLoaded(), "Alert section did not load");
        alertsFrameWindowsSectionPage.ClickMenuItem("Alerts");
        Assert.IsTrue(alertPage.IsLoaded(), "Alert page did not load");
        
        alertPage.ClickButtonByDescription("Click Button to see alert");
        
        Assert.IsTrue(AlertHelper.IsAlertPresent(), "Alert did not appear");
        alertText = AlertHelper.GetAlertText();
        StringAssert.Contains("You clicked a button", alertText, "Alert text mismatch");
        
        AlertHelper.AcceptAlert();
        Assert.IsFalse(AlertHelper.IsAlertPresent(), "Alert did not close after Accept"); // ← Проверка закрытия
        
        alertPage.ClickButtonByDescription("On button click, confirm box will appear");
        
        Assert.IsTrue(AlertHelper.IsAlertPresent(), "Confirm alert did not appear");
        alertText = AlertHelper.GetAlertText();
        StringAssert.Contains("Do you confirm action?", alertText, "Confirm alert text mismatch");
        
        AlertHelper.AcceptAlert();
        Assert.IsFalse(AlertHelper.IsAlertPresent(), "Confirm alert did not close after Accept");
        
        Assert.That(alertPage.GetConfirmResult(), Is.EqualTo("You selected Ok"), "Confirm result text mismatch");
        
        alertPage.ClickButtonByDescription("On button click, prompt box will appear");
        
        Assert.IsTrue(AlertHelper.IsAlertPresent(), "Prompt alert did not appear");
        alertText = AlertHelper.GetAlertText();
        StringAssert.Contains("Please enter your name", alertText, "Prompt alert text mismatch");
        
        string randomText = RandomUtility.GenerateText(10);
        AlertHelper.SendKeysToAlert(randomText);
        
        AlertHelper.AcceptAlert();
        Assert.IsFalse(AlertHelper.IsAlertPresent(), "Prompt alert did not close after Accept"); // ← Проверка закрытия
        
        string expectedResult = $"You entered {randomText}";
        Assert.That(alertPage.GetPromptResult(), Is.EqualTo(expectedResult), "Prompt result text mismatch");
        ;
    }
}