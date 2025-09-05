using TaskTwoTestProject.Utils;
using TestFrameworkProject.DemoQAPages;
using TestFrameworkProject.ProjectDemoQA;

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
        var waitSecondsTime = 10;

        Assert.IsTrue(homePage.IsLoaded(), "Home page did not load");

        Logger.Step(1, "Clicking 'Alerts, Frame & Windows' card");
        homePage.ClickOnCard(testData.Elements.Cards["alertsFrameWindows"]);
        Assert.IsTrue(elementsSectionPage.IsLoaded(), "Alerts, Frame & Windows section did not load");

        Logger.Step(2, "Clicking 'Browser Windows' in left menu");
        leftMenu.ClickMenuItem(testData.Elements.MenuItems["browserWindows"]);
        Assert.IsTrue(browserWindowsPage.IsLoaded(), "Browser Windows page did not load");

        var currentHandle = Browser.Window.CurrentHandle;
        Logger.Step(3, "Clicking 'New Tab' button");
        browserWindowsPage.ClickOnButton(testData.Elements.Buttons["newTab"]);
        Browser.Window.SwitchToLast();
        
        Assert.IsTrue(WaitHelper.WaitForCondition(_ => simplePage.IsLoaded(), TimeSpan.FromSeconds(waitSecondsTime)), "Sample page did not open in new tab");
        Assert.IsTrue(Browser.Window.CurrentUrlContains("sample"), "New tab URL does not contain 'sample'");

        Logger.Step(4, "Closing new tab");
        Browser.Window.CloseCurrent();
        Browser.Window.SwitchTo(currentHandle);
        Assert.IsTrue(browserWindowsPage.IsLoaded(), "Browser Windows page did not restore after closing tab");
        
        Logger.Step(5, "Clicking 'Links' in left menu");
        leftMenu.ClickMenuItem(testData.Elements.MenuItems["links"]);
        Assert.IsTrue(linksPage.IsLoaded(), "Links page did not open");

        currentHandle = Browser.Window.CurrentHandle;
        Logger.Step(6, "Opening 'Home' link in new tab");
        linksPage.OpenLink(testData.Elements.Links["home"]);
        Browser.Window.SwitchToLast();
        Assert.IsTrue(WaitHelper.WaitForCondition(_ => homePage.IsLoaded(), TimeSpan.FromSeconds(waitSecondsTime)), "Home page did not open in new tab");
        Assert.IsTrue(Browser.Window.CurrentUrlContains(testData.Urls.HomePage), "New tab is not on demoqa.com");
        
        Logger.Step(7, "Switching back to Links page");
        Browser.Window.SwitchTo(currentHandle);
        Assert.IsTrue(linksPage.IsLoaded(), "Links page did not restore after switch");
    }
}