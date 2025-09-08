using OpenQA.Selenium;
using TestFrameworkProject.Core.Utils;
using TestFrameworkProject.ProjectDemoQA.Models;

namespace TestFrameworkProject.Core.Elements;

public class UserTable : Table
{
    private readonly By _deleteButtonLocator = By.XPath(".//*[contains(@id, 'delete-record-')]");

    public UserTable() : base(
        tableLocator: By.XPath("//*[@class='web-tables-wrapper']//*[@class='rt-table']"),
        name: "User Table",
        rowLocator: By.XPath(".//*[@class='rt-tr-group']"),
        cellLocator: By.XPath(".//*[@role='gridcell']")
    ) { }

    public bool IsUserPresent(User user)
    {
        Logger.Debug($"[TABLE] Checking if user {user.FirstName} {user.LastName} is present");
        return FindRowByValues(user.FirstName, user.LastName, user.Age.ToString(),
            user.Email, user.Salary.ToString(), user.Department) != null;
    }

    public void DeleteUser(User user)
    {
        Logger.Debug($"[TABLE] Deleting user {user.FirstName} {user.LastName}");

        var row = FindRowByValues(user.FirstName, user.LastName, user.Age.ToString(),
            user.Email, user.Salary.ToString(), user.Department);

        if (row == null)
            throw new NotFoundException($"User {user.FirstName} {user.LastName} not found in table");

        var deleteButton = row.FindElement(_deleteButtonLocator);
        deleteButton.Click();
    }

    public int GetUserCount()
    {
        return GetRows().Count;
    }
}