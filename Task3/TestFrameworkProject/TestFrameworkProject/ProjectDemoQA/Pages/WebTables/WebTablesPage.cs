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
    
    private const string DeleteRecordButtonLocator = ".//span[contains(@id, 'delete-record-')]";
    

    public void ClickAddButton()
    {
        AddButton.Click();
    }
    
    public bool IsUserPresent(User user)
    {
        return FindRow(user) != null;
    }
    
    public int GetRowCount()
    {
        ReadOnlyCollection<IWebElement> rows = FindElements(_recordsLocator);
        return rows.Count;
    }
    
    private IWebElement? FindRow(User user)
    {
        string firstName = user.FirstName;
        string lastName = user.LastName;
        string age = user.Age.ToString();
        string email = user.Email;
        string salary = user.Salary.ToString();
        string department = user.Department;
        
        By userLocator = LocatorsUtility.ConstructXPathLocator(OneRecordLocator, firstName, lastName, age, email, salary, department);

        try
        {
            IWebElement row = Driver.FindElement(userLocator);
            return row;
        }
        catch (NoSuchElementException e)
        {
            return null;
        }
    }
    
    public void DeleteUser(User user)
    {
        var row = FindRow(user);
        
        row.FindElement(By.XPath(DeleteRecordButtonLocator)).Click();
    }
    
    
}