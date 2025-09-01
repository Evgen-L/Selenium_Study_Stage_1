using System.Collections.ObjectModel;
using OpenQA.Selenium;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Pages;

public abstract class BaseForm
{
    protected IWebDriver Driver => DriverManager.Instance.GetDriver();
    
    protected abstract BaseElement UniqueElement { get; }
    
     protected ReadOnlyCollection<IWebElement> FindElements(By by) => Driver.FindElements(by);
     
    
     public bool IsLoaded()
     {
         try
         {
             return UniqueElement.IsDisplayed();
         }
         catch (NoSuchElementException)
         {
             return false;
         }
         catch (StaleElementReferenceException)
         {
             return false;
         }
     }
}