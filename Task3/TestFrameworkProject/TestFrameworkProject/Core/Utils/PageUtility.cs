using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace TaskTwoTestProject.Utils;

public static class ActionUtils
{
    public static void ScrollToElement(IWebDriver? driver, IWebElement? element)
    {
        if (driver is null || element is null ) return;
        
        // new Actions(driver)
        //     .MoveToElement(element)
        //     .Perform();
        
        // JavaScript прокрутка - более надежная
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
    
        // Дополнительный скролл вниз на 100px чтобы убрать header
        ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollBy(0, -100);");
    }
}