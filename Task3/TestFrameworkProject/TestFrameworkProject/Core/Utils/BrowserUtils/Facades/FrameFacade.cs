using OpenQA.Selenium;

namespace TaskTwoTestProject.Utils;

public class FrameFacade
{
    public void SwitchTo(By frameLocator) => FrameHelper.SwitchTo(frameLocator);
    public void SwitchToDefault() => FrameHelper.SwitchToDefault();
}