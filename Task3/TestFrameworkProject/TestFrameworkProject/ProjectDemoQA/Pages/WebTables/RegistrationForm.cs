using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;
using TestFrameworkProject.ProjectDemoQA.Models;

namespace TestFrameworkProject.DemoQAPages;

public class RegistrationForm : BaseForm
{
    private By _headerLocator = By.XPath("//*[@id='registration-form-modal']");  
    private By _submitButtonLocator = By.XPath("//*[@id='submit']");  
    private Label RegistrationFormHeader => new(_headerLocator, "Registration Form Header");
    private Button SubmitButton => new(_submitButtonLocator, "Submit Button");
    
    protected override BaseElement UniqueElement => RegistrationFormHeader;

    private const string TextBoxLocator = "//*[@id='{0}']";

    #region IDs
    
    private const string FirstNameId = "firstName";
    private const string LastNameId = "lastName";
    private const string EmailId = "userEmail";
    private const string AgeId = "age";
    private const string SalaryId = "salary";
    private const string DepartmentId = "department";

    #endregion

    public void EnterUserData(User user)
    {
        Logger.Debug($"[FORM] Entering user {user.FirstName} {user.LastName} data");
        FillTextBox(FirstNameId, user.FirstName);
        FillTextBox(LastNameId, user.LastName);
        FillTextBox(EmailId, user.Email);
        FillTextBox(AgeId, user.Age.ToString());
        FillTextBox(SalaryId, user.Salary.ToString());
        FillTextBox(DepartmentId, user.Department);
    }

    private void FillTextBox(string id, string value)
    {
        Logger.Debug($"[FORM] Filling field: {id} = '{value}'");
        var locator = LocatorsUtility.ConstructXPathLocator(TextBoxLocator, id);
        var textBox = new TextBox(locator, $"{id} Field");
        textBox.TypeText(value);
    }

    public void ClickSubmitForm()
    {
        Logger.Debug("[FORM] Clicking Submit button");
        SubmitButton.Click();
    }
}