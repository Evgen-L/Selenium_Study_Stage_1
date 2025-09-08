using TaskTwoTestProject.Utils;
using TestFrameworkProject.DemoQAPages;
using TestFrameworkProject.ProjectDemoQA;
using TestFrameworkProject.ProjectDemoQA.Models;
using TestFrameworkProject.ProjectDemoQA.Models.TestData;
using TestFrameworkProject.ProjectDemoQA.Models.TestData.ElementsData;

namespace TestFrameworkProject.DemoQATests;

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

        Assert.IsTrue(homePage.IsLoaded(), "Home page did not load");

        Logger.Step(1, "Clicking 'Alerts, Frame & Windows' card");
        homePage.ClickOnCard(testData.Elements.GetCardName(CardName.AlertsFrameWindows));
        Assert.IsTrue(elementsSectionPage.IsLoaded(), "Alerts, Frame & Windows section did not load");

        Logger.Step(2, "Clicking 'Browser Windows' in left menu");
        leftMenu.ClickMenuItem(testData.Elements.GetMenuName(MenuName.BrowserWindows));
        Assert.IsTrue(browserWindowsPage.IsLoaded(), "Browser Windows page did not load");

        var currentHandle = WindowHelper.GetCurrentHandle();
        Logger.Step(3, "Clicking 'New Tab' button");
        browserWindowsPage.ClickOnButton(testData.Elements.GetButtonName(ButtonName.NewTab));
        WindowHelper.SwitchToLast();
        
        Assert.IsTrue(simplePage.WaitForLoad(), "Sample page did not open in new tab");
        Assert.IsTrue(WindowHelper.CurrentUrlContains("sample"), "New tab URL does not contain 'sample'");

        Logger.Step(4, "Closing new tab");
        WindowHelper.CloseCurrent();
        WindowHelper.SwitchTo(currentHandle);
        Assert.IsTrue(browserWindowsPage.IsLoaded(), "Browser Windows page did not restore after closing tab");
        
        Logger.Step(5, "Clicking 'Links' in left menu");
        leftMenu.ClickMenuItem(testData.Elements.GetMenuName(MenuName.Links));
        Assert.IsTrue(linksPage.IsLoaded(), "Links page did not open");

        currentHandle = WindowHelper.GetCurrentHandle();
        Logger.Step(6, "Opening 'Home' link in new tab");
        linksPage.OpenLink(testData.Elements.GetLinkName(LinkName.Home));
        WindowHelper.SwitchToLast();
        Assert.IsTrue(homePage.WaitForLoad(), "Home page did not open in new tab");
        Assert.IsTrue(WindowHelper.CurrentUrlContains(testData.Urls.HomePage), "New tab is not on demoqa.com");
        
        Logger.Step(7, "Switching back to Links page");
        WindowHelper.SwitchTo(currentHandle);
        Assert.IsTrue(linksPage.IsLoaded(), "Links page did not restore after switch");
    }
}