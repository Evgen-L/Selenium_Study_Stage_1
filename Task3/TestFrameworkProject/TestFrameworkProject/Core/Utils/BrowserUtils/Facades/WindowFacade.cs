namespace TaskTwoTestProject.Utils;

public class WindowFacade
{
    public string CurrentHandle => WindowHelper.GetCurrentHandle();
    
    public void SwitchTo(string handle) => WindowHelper.SwitchTo(handle);
    public void SwitchToNext() => WindowHelper.SwitchToNext();
    public void SwitchToLast() => WindowHelper.SwitchToLast();
    public void CloseCurrent() => WindowHelper.CloseCurrent();
    public bool CurrentUrlContains(string value) => WindowHelper.CurrentUrlContains(value);
}