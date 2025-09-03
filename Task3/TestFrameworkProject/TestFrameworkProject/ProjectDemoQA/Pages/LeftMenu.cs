using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class LeftMenu : BaseForm
{
    private By _menuLocator = By.XPath("//*[@class='left-pannel']");
    private Container MenuContainer => new(_menuLocator, "Left Menu");

    private const string MenuItemLocator =
         "//li[contains(@class, 'btn-light') and contains(., '{0}')]";
    
    // private const string MenuItemLocator = 
    //     "//li[contains(@class, 'btn-light')]//span[contains(., '{0}')]";

    private const string SectionHeaderLocator =
        "//li[contains(@class, 'btn-light') and contains(., '{0}')]" +
        "/ancestor::*[@class='element-group']" +
        "//*[contains(@class, 'header-wrapper')]";

    private const string SectionStateLocator =
        "//li[contains(@class, 'btn-light') and contains(., '{0}')]" +
        "/ancestor::*[@class='element-group']" +
        "//*[contains(@class, 'element-list')]";

    protected override BaseElement UniqueElement => MenuContainer;

    public void ClickMenuItem(string itemName)
    {
        Logger.Debug($"[LEFT MENU] Clicking menu item: {itemName}");

        if (!IsSectionExpanded(itemName))
        {
            ExpandSection(itemName);
        }

        var menuItemLocator = LocatorsUtility.ConstructXPathLocator(MenuItemLocator, itemName);
        var menuItem = new Button(menuItemLocator, itemName);

        menuItem.JsActions.ScrollToElement(true, 500);
        menuItem.Click();
    }

    private bool IsSectionExpanded(string itemName)
    {
        try
        {
            var stateLocator = LocatorsUtility.ConstructXPathLocator(SectionStateLocator, itemName);
            var stateElement = Driver.FindElement(stateLocator);

            return stateElement.GetAttribute("class").Contains("show");
        }
        catch (NoSuchElementException)
        {
            Logger.Debug($"[LEFT MENU] Section state element not found for: {itemName}");
            return false;
        }
    }

    private void ExpandSection(string itemName)
    {
        try
        {
            Logger.Debug($"[LEFT MENU] Expanding section for: {itemName}");

            var headerLocator = LocatorsUtility.ConstructXPathLocator(SectionHeaderLocator, itemName);
            var headerButton = new Button(headerLocator, $"{itemName} Section Header");

            headerButton.JsActions.ScrollToElement();
            headerButton.Click();

            WaitHelper.WaitForCondition(driver =>
                    IsSectionExpanded(itemName),
                TimeSpan.FromSeconds(3)
            );

            Logger.Debug($"[LEFT MENU] Section expanded successfully for: {itemName}");
        }
        catch (Exception ex)
        {
            Logger.Error($"[LEFT MENU] Failed to expand section for {itemName}: {ex.Message}");
            throw;
        }
    }
}