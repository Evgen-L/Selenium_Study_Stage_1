using OpenQA.Selenium;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Pages;

public class Href : BaseElement
{
    public Href(By locator, string name) : base(locator, name)
    {
    }

    public override void Click()
    {
        Logger.Debug($"[LINK CLICK] {Name}");
        Element.Click();
    }
    
    public string GetHref()
    {
        var href = Element.GetAttribute("href");
        Logger.Debug($"[GET HREF] {Name} = '{href}'");
        return href;
    }
}