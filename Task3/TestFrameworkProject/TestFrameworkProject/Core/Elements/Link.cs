using OpenQA.Selenium;

namespace TestFrameworkProject.Core.Elements;

public class Link : BaseElement
{
    public Link(By locator, string name) : base(locator, name) { }
}