using OpenQA.Selenium;
using TestFrameworkProject.Core;
using TestFrameworkProject.Core.Driver;
using TestFrameworkProject.Core.Elements;
using TestFrameworkProject.Core.Utils;
using TestFrameworkProject.ProjectDemoQA.Models;

namespace TestFrameworkProject.ProjectDemoQA.Pages.WebTables;

public class WebTablesPage : BaseForm
{
    private By _recordsLocator = By.XPath("//*[@class='rt-tr-group' and .//*[contains(@class, 'rt-tr') and not(contains(@class, '-padRow'))]]");
    private readonly Label _webTablesLabel = new(By.XPath("//*[@class='web-tables-wrapper']"), "Web Tables");
    private readonly Button _addButton = new(By.XPath("//*[@id='addNewRecordButton']"), "Add New");
    protected override string PageTitle => "Web Tables Form";
    protected override BaseElement UniqueElement => _webTablesLabel;

    private const string OneRecordLocator = @"
            //*[@class='rt-tr-group' and not(.//*[contains(@class, '-padRow')])]
            [
                .//*[@role='gridcell'][1][text()='{0}']
                and
                .//*[@role='gridcell'][2][text()='{1}']
                and
                .//*[@role='gridcell'][3][text()='{2}']
                and
                .//*[@role='gridcell'][4][text()='{3}']
                and
                .//*[@role='gridcell'][5][text()='{4}']
                and
                .//*[@role='gridcell'][6][text()='{5}']
            ]";
    private const string DeleteRecordButtonLocator = "//span[contains(@id, 'delete-record-')]";

    public void ClickAddButton()
    {
        Logger.Debug("[WEB TABLES] Clicking 'Add New Record'");
        _addButton.Click();
    }

    public bool IsUserPresent(User user)
    {
        Logger.Debug($"[WEB TABLES] Checking if user {user.FirstName} {user.LastName} is present");
        return FindRow(By.XPath(GetUserLocator(user))) != null;
    }

    public int GetRowCount()
    {
        var count = DriverManager.Instance.GetDriver().FindElements(_recordsLocator).Count;
        Logger.Debug($"[WEB TABLES] Current user count: {count}");
        return count;
    }

    private IWebElement? FindRow(By locator)
    {
        try
        {
            var row = DriverManager.Instance.GetDriver().FindElement(locator);
            Logger.Debug("[WEB TABLES] User found");
            return row;
        }
        catch (NoSuchElementException)
        {
            Logger.Debug("[WEB TABLES] User not found");
            return null;
        }
    }

    private static string GetUserLocator(User user)
    {
        var firstName = user.FirstName;
        var lastName = user.LastName;
        var age = user.Age.ToString();
        var email = user.Email;
        var salary = user.Salary.ToString();
        var department = user.Department;

        var userLocator = string.Format(OneRecordLocator, firstName, lastName, age, email, salary, department);
        return userLocator;
    }

    public void DeleteUser(User user)
    {
        Logger.Debug($"[WEB TABLES] Deleting user {user.FirstName} {user.LastName}");
        var userLocator = GetUserLocator(user);
        var deleteUserButtonLocator = By.XPath($"{userLocator}{DeleteRecordButtonLocator}");

        var deleteButton = new Button(deleteUserButtonLocator, "Delete User Button");
        deleteButton.Click();
    }
}