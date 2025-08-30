using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class Href : BaseElement
{
    public Href(By locator, string name) : base(locator, name)
    {
    }

    public override void Click()
    {
        //логировщик: произошло нажатие на ссылку
        base.Click();
    }
    
    public string GetHref() => Element.GetAttribute("href");
}