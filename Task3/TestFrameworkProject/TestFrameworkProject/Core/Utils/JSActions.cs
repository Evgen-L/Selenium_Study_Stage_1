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
        string script = $@"
                arguments[0].scrollIntoView({alignToTop.ToString().ToLower()});
                window.scrollBy(0, {offset});
            ";
        ExecuteScript(script, Element);
    }
    
    public void ScrollToElementWithAutoOffset()
    {
        var elementRect = ExecuteScript<Dictionary<string, object>>(
            "return arguments[0].getBoundingClientRect();", Element);

        var elementHeight = Convert.ToInt32(elementRect["height"]);
        var viewportHeight = ExecuteScript<int>("return window.innerHeight;");
        
        int offset = -(viewportHeight / 4);

        ScrollToElement(true, offset);
    }
    
    public void Highlight(int durationMs = 200, string color = "red")
    {
        string originalStyle = ExecuteScript<string>(
            "return arguments[0].getAttribute('style');", Element) ?? "";

        ExecuteScript($"arguments[0].style.border='3px solid {color}';", Element);
        // Thread.Sleep(durationMs);
        ExecuteScript($"arguments[0].setAttribute('style', arguments[1]);", Element, originalStyle);
    }
    
    private void ExecuteScript(string script, params object[] args)
    {
        var driver = (IJavaScriptExecutor)Driver;
        driver.ExecuteScript(script, args);
    }

    private T ExecuteScript<T>(string script, params object[] args)
    {
        var driver = (IJavaScriptExecutor)Driver;
        return (T)driver.ExecuteScript(script, args);
    }
}