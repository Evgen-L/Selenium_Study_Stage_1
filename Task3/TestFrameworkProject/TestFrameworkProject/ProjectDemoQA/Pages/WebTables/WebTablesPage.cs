using System.Collections.ObjectModel;
using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;
using TestFrameworkProject.ProjectDemoQA.Models;

namespace TestFrameworkProject.DemoQAPages;

public class WebTablesPage : BaseForm
{
    private By _addButtonLocator = By.XPath("//*[@id='addNewRecordButton']");  
    private By _webTablesContainerLocator = By.XPath("//*[@class='web-tables-wrapper']");  
    private By _recordsLocator = By.XPath("//*[@class='rt-tr-group' and .//*[contains(@class, 'rt-tr') and not(contains(@class, '-padRow'))]]");  
    private Container WebTablesContainer => new(_webTablesContainerLocator, "Web Tables Container");
    private Container AddButton => new(_addButtonLocator, "Add New Button");

    protected override BaseElement UniqueElement => WebTablesContainer;
    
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
        AddButton.Click();
    }
    
    public bool IsUserPresent(User user)
    {
        return FindRow(By.XPath(GetUserLocator(user))) != null;
    }
    
    public int GetRowCount()
    {
        var rows = FindElements(_recordsLocator);
        return rows.Count;
    }
    
    private IWebElement? FindRow(By locator)
    {
        try
        {
            var row = Driver.FindElement(locator);
            return row;
        }
        catch (NoSuchElementException e)
        {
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
        
        var userLocator = LocatorsUtility.XpathToFind(OneRecordLocator, firstName, lastName, age, email, salary, department);
        return userLocator;
    }

    public void DeleteUser(User user)
    {
        var userLocator = GetUserLocator(user);
        FindRow(By.XPath(userLocator));

        var deleteUserButtonLocator = By.XPath($"{userLocator}{DeleteRecordButtonLocator}");
        
        var deleteButton = new Button(deleteUserButtonLocator, "Delete User Button");
        
        deleteButton.JsActions.ScrollToElement();
        deleteButton.Click();
    }
    
    
}