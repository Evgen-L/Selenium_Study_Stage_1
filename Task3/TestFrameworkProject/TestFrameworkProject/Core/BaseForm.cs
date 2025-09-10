using OpenQA.Selenium;
using TestFrameworkProject.Core.Elements;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.Core;

public abstract class BaseForm
{
    protected abstract string PageTitle { get; }
    protected abstract BaseElement UniqueElement { get; }

    public bool WaitForDisplay()
    {
        var timeout = TimeSpan.FromSeconds(ConfigManager.Instance.GetConfig().DriverConfig.DriverSettings.PageLoadingTimeout);
        Logger.Debug($"[PAGE] Wait for display {PageTitle}");
        try
        {
            WaitHelper.WaitForCondition(_ => UniqueElement.IsDisplayed(), timeout);
            Logger.Debug($"[PAGE] {PageTitle} currently displayed");
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            Logger.Debug($"[PAGE] {PageTitle} NOT currently displayed");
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