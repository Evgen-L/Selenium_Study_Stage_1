using OpenQA.Selenium;
using TaskTwoTestProject.Pages;

namespace TestFrameworkProject.DemoQAPages;

public class SimplePage : BaseForm
{
    private readonly Label _label = new(By.XPath("//*[@id='sampleHeading']"), "Simple Page");
    protected override string PageTitle => "Simple Page";
    protected override BaseElement UniqueElement => _label;
}