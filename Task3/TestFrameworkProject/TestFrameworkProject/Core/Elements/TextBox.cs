using OpenQA.Selenium;
using TestFrameworkProject.Core.Driver;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.Core.Elements;

public class TextBox : BaseElement
{
    public TextBox(By locator, string name) : base(locator, name) { }

    public void TypeText(string text)
    {
        Logger.Debug($"[TYPE TEXT] {Name} = '{text}'");
        IWebElement element = DriverManager.Instance.GetDriver().FindElement(_locator);
        element.Clear();
        element.SendKeys(text);
    }
}