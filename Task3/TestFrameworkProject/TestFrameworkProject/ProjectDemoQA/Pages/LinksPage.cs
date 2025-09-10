using OpenQA.Selenium;
using TestFrameworkProject.Core;
using TestFrameworkProject.Core.Elements;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.ProjectDemoQA.Pages;

public class LinksPage : BaseForm
{
    private readonly Label _linksLabel = new(By.XPath("//*[@id='linkWrapper']"), "Links");
    protected override string PageTitle => "Links Form";
    protected override BaseElement UniqueElement => _linksLabel;
    private const string  LinkIdLocator = "//a[@id='{0}']";
    
    public void OpenLinkById(string linkName)
    {
        var linkLocator = LocatorsUtility.ConstructXPathLocator(LinkIdLocator, linkName);
        var link = new Link(linkLocator, linkName);
        link.Click();
    }
}