using OpenQA.Selenium;

namespace TestFrameworkProject.Core.Utils;

public static class LocatorsUtility
{
    public static By ConstructXPathLocator(string locator, params string[] elements)
    {
        return By.XPath(string.Format(locator, elements));
    }
}