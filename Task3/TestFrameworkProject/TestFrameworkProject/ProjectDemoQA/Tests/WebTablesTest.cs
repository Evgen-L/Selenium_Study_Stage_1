using TaskTwoTestProject.Utils;
using TestFrameworkProject.DemoQAPages;
using TestFrameworkProject.ProjectDemoQA;
using TestFrameworkProject.ProjectDemoQA.Models;

namespace TestFrameworkProject.DemoQATests;

public class WebTablesTest : BaseDemoQATest
{
    [TestCaseSource(nameof(GetCase3Users))]
    public void VerifyUserCanAddAndDelete(User user)
    {
        var testData = TestDataManager.GetTestData();
        var homePage = new HomePage();
        var leftMenu = new LeftMenu();
        var elementsSectionPage = new ElementsSectionPage();
        var webTablesPage = new WebTablesPage();
        var registrationForm = new RegistrationForm();
        
        Assert.IsTrue(homePage.IsLoaded(), "Home page did not load");
        
        homePage.ClickOnCard(testData.Elements.Cards["elements"]);
        Assert.IsTrue(elementsSectionPage.IsLoaded(), "Elements section did not load");
        
        leftMenu.ClickMenuItem(testData.Elements.MenuItems["webTables"]);
        Assert.IsTrue(webTablesPage.IsLoaded(), "Web Tables page did not load");
        
        webTablesPage.ClickAddButton();
        Assert.IsTrue(WaitHelper.WaitForCondition(_ => registrationForm.IsLoaded()), "Registration form did not open");
        
        registrationForm.EnterUserData(user);
        registrationForm.ClickSubmitForm();
        Assert.IsTrue(WaitHelper.WaitForCondition(_ => !registrationForm.IsLoaded()), "Registration form did not closed");
        Assert.IsTrue(webTablesPage.IsUserPresent(user), $"User {user.FirstName} {user.LastName} did not appear in table");
        
        var rowCountBeforeDelete = webTablesPage.GetRowCount();
        webTablesPage.DeleteUser(user);
        var rowCountAfterDelete = webTablesPage.GetRowCount();
        Assert.IsFalse(webTablesPage.IsUserPresent(user), $"User {user.FirstName} {user.LastName} still present after delete");
        Assert.That(rowCountAfterDelete, Is.EqualTo(rowCountBeforeDelete - 1), "Row count did not decrease after delete");
    }

    private static IEnumerable<TestCaseData> GetCase3Users()
    {
        var users = TestDataManager.GetTestData().WebTables.Users;
        
        return users.Select(u => new TestCaseData(u).SetName(u.FirstName));
    }
}