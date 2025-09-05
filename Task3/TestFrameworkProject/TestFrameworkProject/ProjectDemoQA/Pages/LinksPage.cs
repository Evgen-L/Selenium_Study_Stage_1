using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class LinksPage : BaseForm
{
    private By _linksContainerLocator = By.XPath("//*[@id='linkWrapper']");
    private readonly Container _linksContainer;
    protected override BaseElement UniqueElement => _linksContainer;
    
    private const string  LinkLocator = "//a[text()='{0}']";

    public LinksPage()
    {
        _linksContainer = new(_linksContainerLocator, "Links Page");
    }

    public void OpenLink(string linkName)
    {
        var linkLocator = LocatorsUtility.ConstructXPathLocator(LinkLocator, linkName);
        var link = new Href(linkLocator, linkName);
        link.Click();
    }
}