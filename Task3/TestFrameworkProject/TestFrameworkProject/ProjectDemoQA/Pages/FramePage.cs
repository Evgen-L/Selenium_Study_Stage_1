using OpenQA.Selenium;
using TestFrameworkProject.Core;
using TestFrameworkProject.Core.Elements;
using TestFrameworkProject.Core.Utils;
using TestFrameworkProject.Core.Utils.BrowserUtils;

namespace TestFrameworkProject.ProjectDemoQA.Pages;

public class FramePage : BaseForm
{
    private By _frameOneLocator = By.XPath("//*[@id='frame1']");
    private By _frameTwoLocator = By.XPath("//*[@id='frame2']");
    private By _frameBodyTextLocator = By.XPath(".//body");
    private readonly Label _framesLabel = new(By.XPath("//*[@class='text-center' and text()='Frames']"), "Frames");
    protected override string PageTitle => "Frame Form";
    protected override BaseElement UniqueElement => _framesLabel;

    public string GetFirstFrameText()
    {
        Logger.Debug("[FRAMES] Switching to Frame 1");
        
        WaitHelper.WaitForElementBeStable(_frameOneLocator);
        FrameHelper.SwitchTo(_frameOneLocator);
        var text = new Label(_frameBodyTextLocator, "First Frame Text").GetText();
        FrameHelper.SwitchToDefault();
        
        Logger.Debug($"[FRAMES] First frame text: '{text}'");
        return text;
    }
    
    public string GetSecondFrameText()
    {
        Logger.Debug("[FRAMES] Switching to Frame 2");
        
        WaitHelper.WaitForElementBeStable(_frameTwoLocator);
        FrameHelper.SwitchTo(_frameTwoLocator);
        var text = new Label(_frameBodyTextLocator, "Second Frame Text").GetText();
        FrameHelper.SwitchToDefault();
        
        Logger.Debug($"[FRAMES] Second frame text: '{text}'");
        return text;
    }
}
