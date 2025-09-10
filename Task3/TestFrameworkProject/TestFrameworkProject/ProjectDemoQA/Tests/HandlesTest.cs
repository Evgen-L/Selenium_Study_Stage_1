using TestFrameworkProject.Core.Extensions;
using TestFrameworkProject.Core.Tests;
using TestFrameworkProject.Core.Utils;
using TestFrameworkProject.Core.Utils.BrowserUtils;
using TestFrameworkProject.ProjectDemoQA.Models.TestData.ElementsData;
using TestFrameworkProject.ProjectDemoQA.Pages;

namespace TestFrameworkProject.ProjectDemoQA.Tests;

public class HandlesTest : BaseDemoQATest
{
    [Test]
    public void VerifyWindowSwitching()
    {
        var testData = TestDataManager.GetTestData();
        var homePage = new HomePage();
        var elementsSectionPage = new ElementsSectionPage();
        var browserWindowsPage = new BrowserWindowsPage();
        var linksPage = new LinksPage();
        var simplePage = new SimplePage();
        var leftMenu = new LeftMenu();

        Assert.That(homePage.WaitForDisplay(), Is.True, "Home page did not load");

        Logger.Step(1, "Clicking 'Alerts, Frame & Windows' card");
        homePage.ClickOnCard(CardName.AlertsFrameWindows.GetDescription());
        Assert.That(elementsSectionPage.WaitForDisplay(), Is.True, "Alerts, Frame & Windows section did not load");

        Logger.Step(2, "Clicking 'Browser Windows' in left menu");
        leftMenu.ClickMenuItem(MenuName.BrowserWindows.GetDescription());
        Assert.That(browserWindowsPage.WaitForDisplay(), Is.True, "Browser Windows page did not load");

        var currentHandle = WindowHelper.GetCurrentHandle();

        Logger.Step(3, "Clicking 'New Tab' button");
        browserWindowsPage.ClickButtonById(ButtonId.NewTab.GetDescription());
        WindowHelper.SwitchToLast();
        Assert.Multiple(() =>
        {
            Assert.That(simplePage.WaitForDisplay(), Is.True, "Sample page did not open in new tab");
            Assert.That(WindowHelper.CurrentUrlContains("sample"), Is.True, "New tab URL does not contain 'sample'");
        });

        Logger.Step(4, "Closing new tab");
        WindowHelper.CloseCurrent();
        WindowHelper.SwitchTo(currentHandle);
        Assert.That(browserWindowsPage.WaitForDisplay(), Is.True, "Browser Windows page did not restore after closing tab");

        Logger.Step(5, "Clicking 'Links' in left menu");
        leftMenu.ClickMenuItem(MenuName.Links.GetDescription());
        Assert.That(linksPage.WaitForDisplay(), Is.True, "Links page did not open");

        currentHandle = WindowHelper.GetCurrentHandle();

        Logger.Step(6, "Opening 'Home' link in new tab");
        linksPage.OpenLinkById(LinkId.Home.GetDescription());
        WindowHelper.SwitchToLast();
        Assert.Multiple(() =>
        {
            Assert.That(homePage.WaitForDisplay(), Is.True, "Home page did not open in new tab");
            Assert.That(WindowHelper.CurrentUrlContains(testData.Urls.HomePage), Is.True, "New tab is not on demoqa.com");
        });

        Logger.Step(7, "Switching back to Links page");
        WindowHelper.SwitchTo(currentHandle);
        Assert.That(linksPage.WaitForDisplay(), Is.True, "Links page did not restore after switch");
    }
}