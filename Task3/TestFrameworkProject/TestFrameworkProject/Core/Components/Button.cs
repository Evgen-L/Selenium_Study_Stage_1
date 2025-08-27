using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class Button : BaseElement
{
    public Button(By locator, string name) : base(locator, name) { }
    
    public override void Click()
    {
        // Логировщик ($"[INFO] Клик по кнопке: {Name}");
        base.Click();
    }
}