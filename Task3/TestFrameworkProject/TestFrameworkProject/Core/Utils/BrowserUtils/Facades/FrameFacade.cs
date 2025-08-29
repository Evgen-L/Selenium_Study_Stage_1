using OpenQA.Selenium;

namespace TaskTwoTestProject.Utils;

public class FrameFacade
{
    public void SwitchTo(By frameLocator) => FrameHelper.SwitchTo(frameLocator);
    public void SwitchTo(string frameNameOrId) => FrameHelper.SwitchTo(frameNameOrId);
    public void SwitchTo(int frameIndex) => FrameHelper.SwitchTo(frameIndex);
    public void SwitchToParent() => FrameHelper.SwitchToParent();
    public void SwitchToDefault() => FrameHelper.SwitchToDefault();
}