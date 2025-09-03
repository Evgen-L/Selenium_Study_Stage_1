using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class NestedFramesPage : BaseForm
{
    private By _framesContainerLocator = By.XPath("//*[@id='framesWrapper']"); // <- локатор не уникальный, надо написать другой
    private By _parentFrameLocator = By.XPath("//*[@id='frame1']");
    private By _childFrameLocator = By.XPath(".//iframe");
    private By _frameBodyTextLocator = By.XPath("//body"); 
    private Container FramesContainer => new(_framesContainerLocator, "Frames Container");

    protected override BaseElement UniqueElement => FramesContainer;
    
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
        
        var text = new Label(By.TagName("p"), "Child Frame Text").GetText(); // <- Пока быстро накидал под тег <p>Child Iframe</p>. Поменять и вынести в поле
        Browser.Frame.SwitchToDefault();
        Logger.Debug($"[NESTED FRAMES] Child frame text: '{text}'");
        return text;
    }
}