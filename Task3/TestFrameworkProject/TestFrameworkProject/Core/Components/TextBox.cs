using OpenQA.Selenium;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Pages;

public class TextBox : BaseElement
{
    public TextBox(By locator, string name) : base(locator, name) { }

    public void TypeText(string text)
    {
        Logger.Debug($"[TYPE TEXT] {Name} = '{text}'");
        Element.Clear();
        Element.SendKeys(text);
    }
}