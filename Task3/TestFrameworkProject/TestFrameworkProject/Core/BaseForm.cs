using OpenQA.Selenium;
using TestFrameworkProject.Core.Elements;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.Core;

public abstract class BaseForm
{
    protected abstract string PageTitle { get; }
    protected abstract BaseElement UniqueElement { get; }
    
    public bool IsLoaded()
    {
        return UniqueElement.IsDisplayed();
    }

    public bool WaitForLoad(TimeSpan? timeout = null)
    {
        Logger.Debug($"[PAGE] Wait for load {PageTitle}");
        try
        {
            WaitHelper.WaitForCondition(_ => UniqueElement.IsDisplayed(), timeout);
            Logger.Debug($"[PAGE] {PageTitle} successfully loaded");
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            Logger.Debug($"[PAGE] {PageTitle} failed to loaded");
            return false;
        }
    }
    
    public bool WaitForClosed(TimeSpan? timeout = null)
    {
        Logger.Debug($"[PAGE] Wait for close {PageTitle}");
        try
        {
            WaitHelper.WaitForCondition(_ => !UniqueElement.IsDisplayed(), timeout);
            Logger.Debug($"[PAGE] {PageTitle} successfully closed");
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            Logger.Debug($"[PAGE] {PageTitle} failed to close");
            return false;
        }
    }
}