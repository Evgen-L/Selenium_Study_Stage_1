using OpenQA.Selenium;

namespace TaskTwoTestProject.Utils;

public static class LocatorsUtility
{
    public static By ConstructXPathLocator(string locator, params string[] elements)
    {
        return By.XPath(XpathToFind(locator, elements));
    }

    public static string XpathToFind(string locator, params string[] elements)
    {
        return string.Format(locator, elements);
    }
}