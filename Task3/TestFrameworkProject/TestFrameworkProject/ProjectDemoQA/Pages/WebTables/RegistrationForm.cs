using OpenQA.Selenium;
using TestFrameworkProject.Core;
using TestFrameworkProject.Core.Elements;
using TestFrameworkProject.Core.Utils;
using TestFrameworkProject.ProjectDemoQA.Models;

namespace TestFrameworkProject.ProjectDemoQA.Pages.WebTables;

public class RegistrationForm : BaseForm
{
    private readonly Label _registrationFormHeader = new(By.XPath("//*[@id='registration-form-modal']"), "Registration Form Header");
    private readonly Button _submitButton = new(By.XPath("//*[@id='submit']"), "Submit");
    protected override string PageTitle => "Registration Form";
    protected override BaseElement UniqueElement => _registrationFormHeader;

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
        Logger.Debug($"[{PageTitle}] Entering user {user.FirstName} {user.LastName} data");
        FillTextBox(FirstNameId, user.FirstName);
        FillTextBox(LastNameId, user.LastName);
        FillTextBox(EmailId, user.Email);
        FillTextBox(AgeId, user.Age.ToString());
        FillTextBox(SalaryId, user.Salary.ToString());
        FillTextBox(DepartmentId, user.Department);
    }

    private void FillTextBox(string id, string value)
    {
        var locator = LocatorsUtility.ConstructXPathLocator(TextBoxLocator, id);
        var textBox = new TextBox(locator, $"{id} Field");
        textBox.TypeText(value);
    }

    public void ClickSubmitForm()
    {
        _submitButton.Click();
    }
}