using TestFrameworkProject.Core.Tests;
using TestFrameworkProject.Core.Utils;
using TestFrameworkProject.ProjectDemoQA.Models.TestData.ElementsData;
using TestFrameworkProject.ProjectDemoQA.Pages;

namespace TestFrameworkProject.ProjectDemoQA.Tests;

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

        Assert.That(homePage.IsLoaded(), Is.True, "Home page did not load");

        Logger.Step(1, "Clicking 'Alerts, Frame & Windows' card");
        homePage.ClickOnCard(testData.Elements.GetCardName(CardName.AlertsFrameWindows));
        Assert.That(elementsSectionPage.IsLoaded(), Is.True, "Alerts, Frame & Windows section did not load");

        Logger.Step(2, "Clicking 'Nested Frames'");
        leftMenu.ClickMenuItem(testData.Elements.GetMenuName(MenuName.NestedFrames));
        Assert.That(nestedFramesPage.IsLoaded(), Is.True, "Nested Frames page did not load");

        var parentFrameText = nestedFramesPage.GetParentFrameText();
        Assert.That(parentFrameText, Is.EqualTo(testData.FrameText.ParentFrame), 
            "Parent frame text mismatch");

        var childFrameText = nestedFramesPage.GetChildFrameText();
        Assert.That(childFrameText, Is.EqualTo(testData.FrameText.ChildFrame), 
            "Child frame text mismatch");

        Logger.Step(3, "Clicking 'Frames'");
        leftMenu.ClickMenuItem(testData.Elements.GetMenuName(MenuName.Frames));
        Assert.IsTrue(framePage.IsLoaded(), "Frames page did not load");

        var firstFrameText = framePage.GetFirstFrameText();
        var secondFrameText = framePage.GetSecondFrameText();
        
        Assert.That(firstFrameText, Is.EqualTo(secondFrameText), "Text in frames mismatch");
    }
}