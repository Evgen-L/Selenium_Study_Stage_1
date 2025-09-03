using OpenQA.Selenium;
using TaskTwoTestProject.Pages;

namespace TestFrameworkProject.DemoQAPages;

public class SimplePage : BaseForm
{
    private By _bodyLocator = By.XPath("//*[@id='sampleHeading']");
    private Container Container => new Container(_bodyLocator, "Simple Page Container");
    protected override BaseElement UniqueElement => Container;
    
    
}