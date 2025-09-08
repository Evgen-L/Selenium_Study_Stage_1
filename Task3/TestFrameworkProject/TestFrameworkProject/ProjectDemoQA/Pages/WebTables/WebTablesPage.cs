using OpenQA.Selenium;
using TestFrameworkProject.Core;
using TestFrameworkProject.Core.Elements;
using TestFrameworkProject.Core.Utils;
using TestFrameworkProject.ProjectDemoQA.Models;

namespace TestFrameworkProject.ProjectDemoQA.Pages.WebTables;

public class WebTablesPage : BaseForm
{
    private readonly Label _webTablesLabel = new(By.XPath("//*[@class='web-tables-wrapper']"), "Web Tables");
    private readonly Button _addButton = new(By.XPath("//*[@id='addNewRecordButton']"), "Add New");
    private readonly UserTable _table = new();

    protected override string PageTitle => "Web Tables Form";
    protected override BaseElement UniqueElement => _webTablesLabel;

    public void ClickAddButton()
    {
        _addButton.Click();
    }

    public int GetRowCount()
    {
        return _table.GetUserCount();
    }

    public void DeleteUser(User user)
    {
        _table.DeleteUser(user);
    }

    public bool WaitForUserAppear(User user, TimeSpan? timeout = null)
    {
        Logger.Debug($"[USER TABLE] Waiting for user {user.FirstName} {user.LastName} to appear");
        return WaitHelper.WaitForCondition(_ => _table.IsUserPresent(user), timeout);
    }

    public bool WaitForUserDisappear(User user, TimeSpan? timeout = null)
    {
        Logger.Debug($"[USER TABLE] Waiting for user {user.FirstName} {user.LastName} to disappear");
        return WaitHelper.WaitForCondition(_ => !_table.IsUserPresent(user), timeout);
    }
}