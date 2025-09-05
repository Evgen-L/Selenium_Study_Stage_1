using OpenQA.Selenium;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Pages;

public abstract class BaseForm
{
    protected virtual string PageTitle { get; }
    protected abstract BaseElement UniqueElement { get; }
    
    public bool IsLoaded()
    {
        return UniqueElement.IsDisplayed();
    }

    public bool WaitForLoad(int secondsTimeout)
    {
        Logger.Debug($"[PAGE] Wait for load {PageTitle}");
        try
        {
            WaitHelper.WaitForCondition(_ => UniqueElement.IsDisplayed(), TimeSpan.FromSeconds(secondsTimeout));
            Logger.Debug($"[PAGE] {PageTitle} successfully loaded");
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            Logger.Debug($"[PAGE] {PageTitle} failed to loaded");
            return false;
        }
    }
}