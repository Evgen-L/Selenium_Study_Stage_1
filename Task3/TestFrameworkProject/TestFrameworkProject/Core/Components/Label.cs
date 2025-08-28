using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class Label : BaseElement
{
    public Label(By locator, string name) : base(locator, name) { }
    
}