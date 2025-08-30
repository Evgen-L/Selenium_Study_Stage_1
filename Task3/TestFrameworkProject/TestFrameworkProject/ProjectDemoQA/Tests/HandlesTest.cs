using TaskTwoTestProject.Utils;
using TestFrameworkProject.DemoQAPages;

namespace TestFrameworkProject.DemoQATests;

public class HandlesTest : BaseDemoQATest
{
    /// <summary>
    /// Черновой вариант, его поправить надо, смотреть комментарии ниже
    /// </summary>
    [Test]
    public void VerifyWindowSwitching()
    {
        var homePage = new HomePage();
        var alertsFrameWindowsSectionPage = new AlertsFrameWindowsSectionPage();
        var browserWindowsPage = new BrowserWindowsPage();
        var linksPage = new LinksPage();
        var simplePage = new SimplePage();
        var leftMenu = new LeftMenu();

        Assert.IsTrue(homePage.IsLoaded(), "Home page did not load");

        homePage.ClickOnCard("Alerts, Frame & Windows");
        Assert.IsTrue(alertsFrameWindowsSectionPage.IsLoaded(), "Alerts, Frame & Windows section did not load");

        leftMenu.ClickMenuItem("Browser Windows");
        Assert.IsTrue(browserWindowsPage.IsLoaded(), "Browser Windows page did not load");

        var currentHandle = Browser.Window.CurrentHandle;

        browserWindowsPage.ClickOn("New Tab");

        Browser.Window.SwitchToLast();

        Assert.IsTrue(simplePage.IsLoaded(), "Sample page did not open in new tab");
        Assert.IsTrue(Browser.Window.CurrentUrlContains("sample"), "New tab URL does not contain 'sample'");

        Browser.Window.CloseCurrent();
        Browser.Window.SwitchTo(currentHandle);

        Assert.IsTrue(browserWindowsPage.IsLoaded(), "Browser Windows page did not restore after closing tab");

        // Из-за реализации пришлось отказаться от нажатия на Elements,
        // вместо этого сразу Links. Надо уточнить, хреново ли это
        // leftMenu.ClickMenuItem("Elements");
        leftMenu.ClickMenuItem("Links");
        Assert.IsTrue(linksPage.IsLoaded(), "Links page did not open");

        linksPage.OpenLink("Home");

        Browser.Window.SwitchToLast();

        Assert.IsTrue(homePage.IsLoaded(), "Home page did not open in new tab");
        Assert.IsTrue(Browser.Window.CurrentUrlContains("demoqa.com"), "New tab is not on demoqa.com");

        //Не совсем корректно что по кейсу переключиться нужно на предыдущую
        //а метод мой называется Next в котором мы в принципе ищем страницу не равную текущей
        Browser.Window.SwitchToNext();

        Assert.IsTrue(linksPage.IsLoaded(), "Links page did not restore after switch");
    }
}