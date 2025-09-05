namespace TaskTwoTestProject.Pages;

public abstract class BaseForm
{
    protected virtual string PageTitle { get; }
    protected abstract BaseElement UniqueElement { get; }
    
    public bool IsLoaded()
    {
        return UniqueElement.IsDisplayed();
    }
}