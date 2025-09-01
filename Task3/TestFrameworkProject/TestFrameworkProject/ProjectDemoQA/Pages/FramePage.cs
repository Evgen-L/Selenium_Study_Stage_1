using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQAPages;

public class FramePage : BaseForm
{
    private By _framesContainerLocator = By.XPath("//*[@id='framesWrapper']"); // <- локатор не уникальный, надо написать другой 
    private By _frameOneLocator = By.XPath("//*[@id='frame1']");
    private By _frameTwoLocator = By.XPath("//*[@id='frame2']");
    private By _frameBodyTextLocator = By.XPath("//body");
    private Container FramesContainer => new(_framesContainerLocator, "Frames Container");
    private Container FrameOne => new(_frameOneLocator, "Frame One");
    private Container FrameTwo => new(_frameTwoLocator, "Frame Two");

    protected override BaseElement UniqueElement => FramesContainer;
    
    public string GetFirstFrameText()
    {
        Browser.Frame.SwitchTo(_frameOneLocator);
        string text = new Label(_frameBodyTextLocator, "First Frame Text").GetText();
        Browser.Frame.SwitchToDefault();
        return text;
    }
    
    public string GetSecondFrameText()
    {
        Browser.Frame.SwitchTo(_frameTwoLocator);
        string text = new Label(_frameBodyTextLocator, "Second Frame Text").GetText();
        Browser.Frame.SwitchToDefault();
        return text;
    }
}