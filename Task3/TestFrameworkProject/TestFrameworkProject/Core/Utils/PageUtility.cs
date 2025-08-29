using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace TaskTwoTestProject.Utils;

public static class PageUtility
{
    public static void ScrollToElement(IWebDriver? driver, IWebElement? element)
    {
        if (driver is null || element is null ) return;
        
        // new Actions(driver) <- Нерабочий вариант, возможно не дописал. Спросить 
        //     .MoveToElement(element)
        //     .Perform();
        
        
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
        
        ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollBy(0, -100);");
    }
}