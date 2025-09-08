using TestFrameworkProject.Core.Tests;
using TestFrameworkProject.Core.Utils;
using TestFrameworkProject.ProjectDemoQA.Models;
using TestFrameworkProject.ProjectDemoQA.Models.TestData.ElementsData;
using TestFrameworkProject.ProjectDemoQA.Pages;
using TestFrameworkProject.ProjectDemoQA.Pages.WebTables;

namespace TestFrameworkProject.ProjectDemoQA.Tests;

public class WebTablesTest : BaseDemoQATest
{
    [TestCaseSource(nameof(GetCase3Users))]
    public void VerifyUserCanAddAndDelete(User user)
    {
        Logger.Step(1, $"Starting test for user: {user.FirstName} {user.LastName}");
        
        var testData = TestDataManager.GetTestData();
        var homePage = new HomePage();
        var leftMenu = new LeftMenu();
        var elementsSectionPage = new ElementsSectionPage();
        var webTablesPage = new WebTablesPage();
        var registrationForm = new RegistrationForm();
        
        Assert.IsTrue(homePage.IsLoaded(), "Home page did not load");
        
        Logger.Step(2, "Clicking 'Elements' card");
        homePage.ClickOnCard(testData.Elements.GetCardName(CardName.Elements));
        Assert.IsTrue(elementsSectionPage.IsLoaded(), "Elements section did not load");
        
        Logger.Step(3, "Clicking 'Web Tables' in left menu");
        leftMenu.ClickMenuItem(testData.Elements.GetMenuName(MenuName.WebTables));
        Assert.IsTrue(webTablesPage.IsLoaded(), "Web Tables page did not load");
        
        Logger.Step(4, "Clicking 'Add' button");
        webTablesPage.ClickAddButton();
        Assert.IsTrue(registrationForm.WaitForLoad(), "Registration form did not open");
        
        Logger.Step(5, "Filling registration form");
        registrationForm.EnterUserData(user);
        registrationForm.ClickSubmitForm();
        Assert.IsTrue(registrationForm.WaitForClosed(), "Registration form did not close");
        
        Logger.Step(6, "Verifying user appears in table");
        Assert.IsTrue(webTablesPage.IsUserPresent(user), $"User {user.FirstName} {user.LastName} did not appear in table");
        
        var rowCountBeforeDelete = webTablesPage.GetRowCount();
        Logger.Step(7, "Deleting user");
        webTablesPage.DeleteUser(user);
        var rowCountAfterDelete = webTablesPage.GetRowCount();
        
        Logger.Step(8, "Verifying user is deleted");
        Assert.IsFalse(webTablesPage.IsUserPresent(user), $"User {user.FirstName} {user.LastName} still present after delete");
        Assert.That(rowCountAfterDelete, Is.EqualTo(rowCountBeforeDelete - 1), "Row count did not decrease after delete");
    }

    private static IEnumerable<TestCaseData> GetCase3Users()
    {
        var users = TestDataManager.GetTestData().WebTables.Users;
        
        return users.Select(u => new TestCaseData(u).SetName(u.FirstName));
    }
}