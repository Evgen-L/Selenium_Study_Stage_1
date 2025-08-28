using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class Container : BaseElement
{
    public Container(By locator, string name) : base(locator, name) { }
}