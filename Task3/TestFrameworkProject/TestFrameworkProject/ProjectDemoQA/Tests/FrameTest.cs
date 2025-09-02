using TestFrameworkProject.DemoQAPages;
using TestFrameworkProject.ProjectDemoQA;

namespace TestFrameworkProject.DemoQATests;

public class FrameTest : BaseDemoQATest
{
    [Test]
    public void VerifyFrames()
    {
        var testData = TestDataManager.GetTestData();
        var homePage = new HomePage();
        var leftMenu = new LeftMenu();
        var elementsSectionPage = new ElementsSectionPage();
        var nestedFramesPage = new NestedFramesPage();
        var framePage = new FramePage();

        Assert.IsTrue(homePage.IsLoaded(), "Home page did not load");

        homePage.ClickOnCard(testData.Elements.Cards["alertsFrameWindows"]);
        Assert.IsTrue(elementsSectionPage.IsLoaded(), "Alerts, Frame & Windows section did not load");

        leftMenu.ClickMenuItem(testData.Elements.MenuItems["nestedFrames"]);
        Assert.IsTrue(nestedFramesPage.IsLoaded(), "Nested Frames page did not load");

        var parentFrameText = nestedFramesPage.GetParentFrameText();
        Assert.That(parentFrameText, Is.EqualTo(testData.FrameText.ParentFrame), 
            "Parent frame text mismatch");

        var childFrameText = nestedFramesPage.GetChildFrameText();
        Assert.That(childFrameText, Is.EqualTo(testData.FrameText.ChildFrame), 
            "Child frame text mismatch");

        leftMenu.ClickMenuItem(testData.Elements.MenuItems["frames"]);
        Assert.IsTrue(framePage.IsLoaded(), "Frames page did not load");

        var firstFrameText = framePage.GetFirstFrameText();
        var secondFrameText = framePage.GetSecondFrameText();
        
        Assert.That(firstFrameText, Is.EqualTo(secondFrameText), "Text in frames mismatch");
    }
}