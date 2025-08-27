using OpenQA.Selenium;

namespace TaskTwoTestProject.Pages;

public class TextBox : BaseElement
{
    public TextBox(By locator, string name) : base(locator, name) { }

    public void TypeText(string text)
    {
        Element.Clear();
        Element.SendKeys(text);
    }
}