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
    
    public LeftMenu LeftMenu => new();
    
    public string GetParentFrameText()
    {
        Browser.Frame.SwitchTo(_parentFrameLocator);
        string text = new Label(_frameBodyTextLocator, "Parent Frame Text").GetText();
        Browser.Frame.SwitchToDefault();
        return text;
    }
    
    public string GetChildFrameText()
    {
        Browser.Frame.SwitchTo(_parentFrameLocator);
        Browser.Frame.SwitchTo(_childFrameLocator);
        
        string text = new Label(By.TagName("p"), "Child Frame Text").GetText(); // <- Пока быстро накидал под тег <p>Child Iframe</p>. Поменять и вынести в поле
        Browser.Frame.SwitchToDefault();
        return text;
    }
}