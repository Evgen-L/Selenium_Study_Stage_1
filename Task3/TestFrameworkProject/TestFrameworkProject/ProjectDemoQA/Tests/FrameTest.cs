using TestFrameworkProject.DemoQAPages;

namespace TestFrameworkProject.DemoQATests;

public class FrameTest : BaseDemoQATest
{
    [Test]
    public void VerifyFrames()
    {
        var homePage = new HomePage();
        var alertsFrameWindowsSectionPage = new AlertsFrameWindowsSectionPage();
        var nestedFramesPage = new NestedFramesPage();
        var framePage = new FramePage();

        Assert.IsTrue(homePage.IsLoaded(), "Home page did not load");

        homePage.ClickOnCard("Alerts, Frame & Windows");
        Assert.IsTrue(alertsFrameWindowsSectionPage.IsLoaded(), "Alerts, Frame & Windows section did not load");

        alertsFrameWindowsSectionPage.LeftMenu.ClickMenuItem("Nested Frames");
        Assert.IsTrue(nestedFramesPage.IsLoaded(), "Nested Frames page did not load");

        string parentFrameText = nestedFramesPage.GetParentFrameText();
        StringAssert.Contains("Parent frame", parentFrameText, "Parent frame text did not contain 'Parent frame'");

        string childFrameText = nestedFramesPage.GetChildFrameText();
        StringAssert.Contains("Child Iframe", childFrameText, "Child frame text did not contain 'Child Iframe'");

        nestedFramesPage.LeftMenu.ClickMenuItem("Frames");
        Assert.IsTrue(framePage.IsLoaded(), "Frames page did not load");

        string firstFrameText = framePage.GetFirstFrameText();
        string secondFrameText = framePage.GetSecondFrameText();

        Assert.That(firstFrameText, Is.Not.Null.And.Not.Empty, "First frame text is empty");
        Assert.That(secondFrameText, Is.Not.Null.And.Not.Empty, "Second frame text is empty");
        Assert.That(firstFrameText, Is.EqualTo(secondFrameText), "Text in frames mismatch");
    }
}