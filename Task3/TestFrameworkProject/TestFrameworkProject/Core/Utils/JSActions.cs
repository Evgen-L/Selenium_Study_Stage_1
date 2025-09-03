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
        
        var script = $@"
                arguments[0].scrollIntoView({alignToTop.ToString().ToLower()});
                window.scrollBy(0, {offset});
            ";
        ExecuteScript(script, Element);
    }
    
    // public void ScrollToElement(bool alignToTop = true, int offset = 0)
    // {
    //     Logger.Debug($"[JS] Scroll to element: {Element.TagName}, alignToTop: {alignToTop}, offset: {offset}");
    //     
    //     JsScriptHelper.Execute(Driver, "scroll.js", Element, alignToTop, offset);
    //     Thread.Sleep(1500);
    // }
    
    // public void ScrollToElement(bool alignToTop = true, int offset = 0)
    // {
    //     Logger.Debug($"[Actions] Scroll to element");
    //     
    //     new Actions(Driver).MoveToElement(Element).Perform();
    // }
    
    private void ExecuteScript(string script, params object[] args)
    {
        var driver = (IJavaScriptExecutor)Driver;
        driver.ExecuteScript(script, args);
    }
}