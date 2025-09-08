using OpenQA.Selenium;
using TestFrameworkProject.Core;
using TestFrameworkProject.Core.Elements;
using TestFrameworkProject.Core.Utils;
using TestFrameworkProject.Core.Utils.BrowserUtils;

namespace TestFrameworkProject.ProjectDemoQA.Pages;

public class NestedFramesPage : BaseForm
{
    private By _parentFrameLocator = By.XPath("//*[@id='frame1']");
    private By _childFrameLocator = By.XPath(".//iframe");
    private By _frameBodyTextLocator = By.XPath("//body"); 
    private By _childLabelLocator = By.XPath(".//p"); 
    private readonly Label _framesLabel = new(By.XPath("//*[@class='text-center' and text()='Nested Frames']"), "Nested Frames");
    protected override string PageTitle => "Nested Frames Form";
    protected override BaseElement UniqueElement => _framesLabel;

    public string GetParentFrameText()
    {
        Logger.Debug("[NESTED FRAMES] Switching to Parent Frame");
        WaitHelper.WaitForElementBeStable(_parentFrameLocator);
        FrameHelper.SwitchTo(_parentFrameLocator);
        var text = new Label(_frameBodyTextLocator, "Parent Frame Text").GetText();
        FrameHelper.SwitchToDefault();
        Logger.Debug($"[NESTED FRAMES] Parent frame text: '{text}'");
        return text;
    }

    public string GetChildFrameText()
    {
        Logger.Debug("[NESTED FRAMES] Switching to Child Frame");
        WaitHelper.WaitForElementBeStable(_parentFrameLocator);
        FrameHelper.SwitchTo(_parentFrameLocator);
        
        WaitHelper.WaitForElementBeStable(_childFrameLocator);
        FrameHelper.SwitchTo(_childFrameLocator);
        
        var text = new Label(_childLabelLocator, "Child Frame Text").GetText(); 
        FrameHelper.SwitchToDefault();
        Logger.Debug($"[NESTED FRAMES] Child frame text: '{text}'");
        return text;
    }
}