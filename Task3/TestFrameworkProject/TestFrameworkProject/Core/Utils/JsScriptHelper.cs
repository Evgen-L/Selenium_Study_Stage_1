using OpenQA.Selenium;
using TestFrameworkProject.Core.Driver;

namespace TestFrameworkProject.Core.Utils;

public class JsScriptHelper
{
    private static readonly string ScriptsFolder = ProjectPathsUtility.GetJsScriptsPath();
    
    public static void ScrollToElement(IWebElement element, bool alignToTop = true, int offset = 0)
    {
        Logger.Debug($"[JS] Scroll to element: {element.TagName}, alignToTop: {alignToTop}, offset: {offset}");
        
        Execute(DriverManager.Instance.GetDriver(), "scroll.js", element, alignToTop, offset);
    }
    
    private static string LoadScript(string fileName)
    {
        var path = Path.Combine(ScriptsFolder, fileName);
        if (!File.Exists(path))
            throw new FileNotFoundException($"JS script not found: {path}");

        return File.ReadAllText(path);
    }
    
    private static object Execute(IWebDriver driver, string scriptFileName, params object[] args)
    {
        var script = LoadScript(scriptFileName);
        var js = (IJavaScriptExecutor)driver;
        return js.ExecuteScript(script, args);
    }
}