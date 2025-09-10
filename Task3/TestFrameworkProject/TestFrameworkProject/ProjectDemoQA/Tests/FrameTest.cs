using TestFrameworkProject.Core.Extensions;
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

        Assert.That(homePage.WaitForDisplay(), Is.True, "Home page did not load");

        Logger.Step(1, "Clicking 'Alerts, Frame & Windows' card");
        homePage.ClickOnCard(CardName.AlertsFrameWindows.GetDescription());
        Assert.That(elementsSectionPage.WaitForDisplay(), Is.True, "Alerts, Frame & Windows section did not load");

        Logger.Step(2, "Clicking 'Nested Frames'");
        leftMenu.ClickMenuItem(MenuName.NestedFrames.GetDescription());
        Assert.That(nestedFramesPage.WaitForDisplay(), Is.True, "Nested Frames page did not load");

        var parentFrameText = nestedFramesPage.GetParentFrameText();
        Assert.That(parentFrameText, Is.EqualTo(testData.FrameText.ParentFrame),
            "Parent frame text mismatch");

        var childFrameText = nestedFramesPage.GetChildFrameText();
        Assert.That(childFrameText, Is.EqualTo(testData.FrameText.ChildFrame),
            "Child frame text mismatch");

        Logger.Step(3, "Clicking 'Frames'");
        leftMenu.ClickMenuItem(MenuName.Frames.GetDescription());
        Assert.That(framePage.WaitForDisplay(), Is.True, "Frames page did not load");

        var firstFrameText = framePage.GetFirstFrameText();
        var secondFrameText = framePage.GetSecondFrameText();

        Assert.That(firstFrameText, Is.EqualTo(secondFrameText), "Text in frames mismatch");
    }
}