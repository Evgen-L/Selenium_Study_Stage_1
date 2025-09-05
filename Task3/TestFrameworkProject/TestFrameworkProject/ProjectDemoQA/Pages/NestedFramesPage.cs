using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class NestedFramesPage : BaseForm
{
    private By _framesContainerLocator = By.XPath("//*[@class='text-center' and text()='Nested Frames']");
    private By _parentFrameLocator = By.XPath("//*[@id='frame1']");
    private By _childFrameLocator = By.XPath(".//iframe");
    private By _frameBodyTextLocator = By.XPath("//body"); 
    private By _childLabelLocator = By.XPath(".//p"); 
    private readonly Container _framesContainer;

    protected override BaseElement UniqueElement => _framesContainer;

    public NestedFramesPage()
    {
        _framesContainer = new(_framesContainerLocator, "Frames Container");
    }

    public string GetParentFrameText()
    {
        Logger.Debug("[NESTED FRAMES] Switching to Parent Frame");
        WaitHelper.WaitForElementBeStable(_parentFrameLocator);
        Browser.Frame.SwitchTo(_parentFrameLocator);
        var text = new Label(_frameBodyTextLocator, "Parent Frame Text").GetText();
        Browser.Frame.SwitchToDefault();
        Logger.Debug($"[NESTED FRAMES] Parent frame text: '{text}'");
        return text;
    }

    public string GetChildFrameText()
    {
        Logger.Debug("[NESTED FRAMES] Switching to Child Frame");
        WaitHelper.WaitForElementBeStable(_parentFrameLocator);
        Browser.Frame.SwitchTo(_parentFrameLocator);
        
        WaitHelper.WaitForElementBeStable(_childFrameLocator);
        Browser.Frame.SwitchTo(_childFrameLocator);
        
        var text = new Label(_childLabelLocator, "Child Frame Text").GetText(); 
        Browser.Frame.SwitchToDefault();
        Logger.Debug($"[NESTED FRAMES] Child frame text: '{text}'");
        return text;
    }
}