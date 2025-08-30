using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class LinksPage : BaseForm
{
    private By _linksContainerLocator = By.XPath("//*[@id='linkWrapper']");
    private Container LinksContainer => new Container(_linksContainerLocator, "Links Page");
    protected override BaseElement UniqueElement => LinksContainer;
    
    private const string  LinkLocator = "//a[text()='{0}']";

    public void OpenLink(string linkName)
    {
        By linkLocator = LocatorsUtility.ConstructXPathLocator(LinkLocator, linkName);
        Href link = new Href(linkLocator, linkName);
        link.Click();
    }
}