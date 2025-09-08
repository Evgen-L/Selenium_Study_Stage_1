using OpenQA.Selenium;

namespace TestFrameworkProject.Core.Elements;

public class Label : BaseElement
{
    public Label(By locator, string name) : base(locator, name) { }
}