using System.Reflection;
using OpenQA.Selenium;

namespace TaskTwoTestProject.Utils;

public class JsScriptHelper
{
    private static readonly string ScriptsFolder = ProjectPathsUtility.GetJsScriptsPath();
    
    public static string LoadScript(string fileName)
    {
        var path = Path.Combine(ScriptsFolder, fileName);
        if (!File.Exists(path))
            throw new FileNotFoundException($"JS script not found: {path}");

        return File.ReadAllText(path);
    }
    
    public static object Execute(IWebDriver driver, string scriptFileName, params object[] args)
    {
        var script = LoadScript(scriptFileName);
        var js = (IJavaScriptExecutor)driver;
        return js.ExecuteScript(script, args);
    }
}