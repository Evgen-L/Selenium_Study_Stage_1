using OpenQA.Selenium;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Pages;

public class Button : BaseElement
{
    public Button(By locator, string name) : base(locator, name) { }
    
    public override void Click()
    {
        Logger.Debug($"[BUTTON CLICK] {Name}");
        Element.Click();
    }
}