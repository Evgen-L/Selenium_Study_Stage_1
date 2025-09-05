using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class Link : BaseElement
{
    public Link(By locator, string name) : base(locator, name) { }
}