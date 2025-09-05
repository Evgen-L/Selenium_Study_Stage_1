using OpenQA.Selenium;
using TaskTwoTestProject.Pages;

namespace TestFrameworkProject.DemoQAPages;

public class ElementsSectionPage : BaseForm
{
    private By _labelLocator = By.XPath("//*[contains(text(), 'Please select an item from left to start practice.')]");
    private readonly Label _label;
    protected override BaseElement UniqueElement => _label;


    public ElementsSectionPage()
    {
        _label = new (_labelLocator, "Section Page");
    }
}