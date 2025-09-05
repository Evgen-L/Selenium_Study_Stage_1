using OpenQA.Selenium;
using TaskTwoTestProject.Pages;

namespace TestFrameworkProject.DemoQAPages;

public class SimplePage : BaseForm
{
    private By _bodyLocator = By.XPath("//*[@id='sampleHeading']");
    private readonly Container _container;
    protected override BaseElement UniqueElement => _container;

    public SimplePage()
    {
        _container = new(_bodyLocator, "Simple Page Container");
    }
}