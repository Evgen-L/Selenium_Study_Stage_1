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

        Assert.IsTrue(homePage.IsLoaded(), "Home page did not load");

        homePage.ClickOnCard(testData.Elements.Cards["alertsFrameWindows"]);
        Assert.IsTrue(elementsSectionPage.IsLoaded(), "Alerts, Frame & Windows section did not load");

        leftMenu.ClickMenuItem(testData.Elements.MenuItems["browserWindows"]);
        Assert.IsTrue(browserWindowsPage.IsLoaded(), "Browser Windows page did not load");

        var currentHandle = Browser.Window.CurrentHandle;
        browserWindowsPage.ClickOn(testData.Elements.Buttons["newTab"]);
        Browser.Window.SwitchToLast();
        Assert.IsTrue(simplePage.IsLoaded(), "Sample page did not open in new tab");
        Assert.IsTrue(Browser.Window.CurrentUrlContains("sample"), "New tab URL does not contain 'sample'");

        Browser.Window.CloseCurrent();
        Browser.Window.SwitchTo(currentHandle);
        Assert.IsTrue(browserWindowsPage.IsLoaded(), "Browser Windows page did not restore after closing tab");
        
        leftMenu.ClickMenuItem(testData.Elements.MenuItems["links"]);
        Assert.IsTrue(linksPage.IsLoaded(), "Links page did not open");

        currentHandle = Browser.Window.CurrentHandle;
        linksPage.OpenLink(testData.Elements.Links["home"]);
        Browser.Window.SwitchToLast();
        Assert.IsTrue(homePage.IsLoaded(), "Home page did not open in new tab");
        Assert.IsTrue(Browser.Window.CurrentUrlContains(testData.Urls.HomePage), "New tab is not on demoqa.com");
        
        Browser.Window.SwitchTo(currentHandle);
        Assert.IsTrue(linksPage.IsLoaded(), "Links page did not restore after switch");
    }
}