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
        By menuItemLocator = LocatorsUtility.ConstructXPathLocator(MenuItemLocator, label);
        By listContainerLocator = LocatorsUtility.ConstructXPathLocator(ListContainerLocator, label);

        try
        {
            var listContainer = Driver.FindElement(listContainerLocator);

            // Если нет класса 'show' — значит, меню свёрнуто
            if (!listContainer.GetAttribute("class").Contains("show"))
            {
                // В этом случае надо найти заголовок(секцию) и раскрыть
                By headerLocator = LocatorsUtility.ConstructXPathLocator(SectionLocator, label);
                Button headerButton = new Button(headerLocator, $"Header for {label}");
                headerButton.JsActions.ScrollToElement();
                headerButton.Click();
                
                WaitHelper.WaitForCondition(driver =>
                    driver.FindElement(listContainerLocator)
                        .GetAttribute("class").Contains("show")
                );
            }
        }
        catch (NoSuchElementException)
        {
            
        }
        
        Button menuItem = new Button(menuItemLocator, label);
        menuItem.JsActions.ScrollToElement();
        menuItem.Click();
    }
}