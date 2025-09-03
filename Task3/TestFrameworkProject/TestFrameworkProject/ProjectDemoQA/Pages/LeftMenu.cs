using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class LeftMenu : BaseForm
{
    private By _menuLocator = By.XPath("//*[@class='left-pannel']");
    private Container MenuContainer => new Container(_menuLocator, "Left Menu");


    
    // "Browser Windows", "Links"
    private const string MenuItemLocator = 
        "//li[contains(@class, 'btn') and contains(@class, 'btn-light') and contains(., '{0}')]";

    // "Elements", "Alerts, Frame & Windows"
    private const string SectionLocator =
        "//li[@class='btn btn-light ' and contains(., '{0}')]" +
        "/ancestor::div[@class='element-group']" +
        "//div[contains(@class, 'header-wrapper')]";

    // (collapse/show)
    private const string ListContainerLocator =
        "//li[@class='btn btn-light ' and contains(., '{0}')]" +
        "/ancestor::div[@class='element-group']" +
        "//div[contains(@class, 'element-list')]";

    protected override BaseElement UniqueElement => MenuContainer;

    // public void ClickMenuItem(string label)
    // {
    //     By menuItemLocator = LocatorsUtility.ConstructXPathLocator(MenuItemLocator, label);
    //     Button menuItem = new Button(menuItemLocator, label);
    //     
    //     menuItem.JsActions.ScrollToElement();
    //     
    //     menuItem.Click();
    // }

    public void ClickMenuItem(string label)
    {
        Logger.Debug($"[LEFT MENU] Clicking menu item: {label}");
        var menuItemLocator = LocatorsUtility.ConstructXPathLocator(MenuItemLocator, label);
        var listContainerLocator = LocatorsUtility.ConstructXPathLocator(ListContainerLocator, label);

        try
        {
            var listContainer = Driver.FindElement(listContainerLocator);

            if (!listContainer.GetAttribute("class").Contains("show"))
            {
                var headerLocator = LocatorsUtility.ConstructXPathLocator(SectionLocator, label);
                var headerButton = new Button(headerLocator, $"Header for {label}");
                headerButton.JsActions.ScrollToElement();
                headerButton.Click();

                Logger.Debug($"[LEFT MENU] Wait for expanding section for: {label}");
                WaitHelper.WaitForCondition(driver =>
                    driver.FindElement(listContainerLocator)
                        .GetAttribute("class").Contains("show")
                );
            }
        }
        catch (NoSuchElementException)
        {
            Logger.Debug($"[LEFT MENU] No section {label}");
        }

        var menuItem = new Button(menuItemLocator, label);
        menuItem.JsActions.ScrollToElement();
        menuItem.Click();
    }
}