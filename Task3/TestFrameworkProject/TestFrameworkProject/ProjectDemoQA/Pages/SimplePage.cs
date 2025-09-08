using OpenQA.Selenium;
using TestFrameworkProject.Core;
using TestFrameworkProject.Core.Elements;

namespace TestFrameworkProject.ProjectDemoQA.Pages;

public class SimplePage : BaseForm
{
    private readonly Label _label = new(By.XPath("//*[@id='sampleHeading']"), "Simple Page");
    protected override string PageTitle => "Simple Page";
    protected override BaseElement UniqueElement => _label;
}