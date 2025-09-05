using OpenQA.Selenium;

namespace TaskTwoTestProject.Utils;

public class JsActions
{
    private readonly Func<IWebElement> _findElement;
    private IWebElement Element => _findElement();
    
    private IWebDriver Driver => DriverManager.Instance.GetDriver();

    public JsActions(Func<IWebElement> findElement)
    {
        _findElement = findElement;
    }
    
    public void ScrollToElement(bool alignToTop = true, int offset = 0)
    {
        Logger.Debug($"[JS] Scroll to element: {Element.TagName}, alignToTop: {alignToTop}, offset: {offset}");
        
        JsScriptHelper.Execute(Driver, "scroll.js", Element, alignToTop, offset);
    }
}