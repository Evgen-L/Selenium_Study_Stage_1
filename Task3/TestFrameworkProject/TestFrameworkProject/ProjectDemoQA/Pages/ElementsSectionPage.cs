using OpenQA.Selenium;
using TestFrameworkProject.Core;
using TestFrameworkProject.Core.Elements;

namespace TestFrameworkProject.ProjectDemoQA.Pages;

public class ElementsSectionPage : BaseForm
{
    private readonly Label _label = new(By.XPath("//*[contains(text(), 'Please select an item from left to start practice.')]"), "Section Form");
    protected override string PageTitle => "Elements Section Form";
    protected override BaseElement UniqueElement => _label;
}