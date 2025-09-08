using OpenQA.Selenium;
using TestFrameworkProject.Core;
using TestFrameworkProject.Core.Driver;
using TestFrameworkProject.Core.Elements;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.ProjectDemoQA.Pages;

public class LeftMenu : BaseForm
{
    private readonly Label _menuLabel = new(By.XPath("//*[@class='left-pannel']"), "Left Menu");
    private const string MenuItemLocator =
         "//li[contains(@class, 'btn-light') and contains(., '{0}')]";
    
    private const string SectionHeaderLocator =
        "//li[contains(@class, 'btn-light') and contains(., '{0}')]" +
        "/ancestor::*[@class='element-group']" +
        "//*[contains(@class, 'header-wrapper')]";

    private const string SectionStateLocator =
        "//li[contains(@class, 'btn-light') and contains(., '{0}')]" +
        "/ancestor::*[@class='element-group']" +
        "//*[contains(@class, 'element-list')]";
    protected override string PageTitle => "Left Menu Form";
    protected override BaseElement UniqueElement => _menuLabel;

    public void ClickMenuItem(string itemName)
    {
        if (!IsSectionExpanded(itemName))
        {
            ExpandSection(itemName);
        }

        var menuItemLocator = LocatorsUtility.ConstructXPathLocator(MenuItemLocator, itemName);
        var menuItem = new Button(menuItemLocator, itemName);

        menuItem.Click();
    }

    private bool IsSectionExpanded(string itemName)
    {
        try
        {
            var stateLocator = LocatorsUtility.ConstructXPathLocator(SectionStateLocator, itemName);
            var stateElement = DriverManager.Instance.GetDriver().FindElement(stateLocator);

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
            
            headerButton.Click();

            WaitHelper.WaitForCondition(_ =>
                    IsSectionExpanded(itemName),
                TimeSpan.FromSeconds(ConfigManager.Instance.GetConfig().DriverConfig.DriverSettings.ExpandSecondsTimeout)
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