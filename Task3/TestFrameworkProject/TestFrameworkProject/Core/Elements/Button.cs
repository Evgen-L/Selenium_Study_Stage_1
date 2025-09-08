using OpenQA.Selenium;

namespace TestFrameworkProject.Core.Elements;

public class Button : BaseElement
{
    public Button(By locator, string name) : base(locator, name) { }
}