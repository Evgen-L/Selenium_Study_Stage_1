namespace TaskTwoTestProject.Utils;

public class AlertFacade
{
    public void Accept() => AlertHelper.AcceptAlert();
    public void Dismiss() => AlertHelper.DismissAlert();
    public string GetText() => AlertHelper.GetAlertText();
    public bool IsPresent(TimeSpan? timeout = null) => AlertHelper.IsAlertPresent(timeout);
    public void SendKeys(string text) => AlertHelper.SendKeysToAlert(text);
    public void SendKeysAndAccept(string text) => AlertHelper.SendKeysToAlertAndAccept(text);
}