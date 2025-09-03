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
             bool loaded = UniqueElement.IsDisplayed();
             if (loaded)
                 Logger.Debug($"[PAGE LOADED] {GetType().Name}");
             else
                 Logger.Debug($"[PAGE NOT LOADED] {GetType().Name}");
             return loaded;
         }
         catch (NoSuchElementException)
         {
             Logger.Debug($"[PAGE NOT LOADED] {GetType().Name} - Unique element not found");
             return false;
         }
         catch (StaleElementReferenceException)
         {
             Logger.Debug($"[PAGE NOT LOADED] {GetType().Name} - Stale element");
             return false;
         }
     }
}