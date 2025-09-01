using TaskTwoTestProject.Utils;
using TestFrameworkProject.DemoQAPages;
using TestFrameworkProject.ProjectDemoQA.Models;

namespace TestFrameworkProject.DemoQATests;

public class WebTablesTest : BaseDemoQATest
{
    private static readonly string TestDataPath = ProjectPathsUtility.GetDataFilePath("testdata.json");
/// <summary>
/// Зарефакториь получение данных, вейт формы регистрации тоже за ассертить, возможно поменять реализацию WebTablesPage
/// </summary>
/// <param name="user"></param>
    [TestCaseSource(nameof(GetCase3Users))]
    public void VerifyUserCanAddAndDelete(User user)
    {
        var homePage = new HomePage();
        var leftMenu = new LeftMenu();
        var elementsSectionPage = new ElementsSectionPage();
        var webTablesPage = new WebTablesPage();
        var registrationForm = new RegistrationForm();
        
        Assert.IsTrue(homePage.IsLoaded(), "Home page did not load");
        
        homePage.ClickOnCard("Elements");
        Assert.IsTrue(elementsSectionPage.IsLoaded(), "Elements section did not load");
        
        leftMenu.ClickMenuItem("Web Tables");
        Assert.IsTrue(webTablesPage.IsLoaded(), "Web Tables page did not load");
        
        int rowCountBefore = webTablesPage.GetRowCount();
        
        webTablesPage.ClickAddButton();

        WaitHelper.WaitForCondition(_ => registrationForm.IsLoaded());
        
        Assert.IsTrue(registrationForm.IsLoaded(), "Registration form did not open");
        
        registrationForm.EnterUserData(user);
        registrationForm.ClickSubmitForm();
        
        WaitHelper.WaitForCondition(driver => !registrationForm.IsLoaded());
        
        int rowCountAfter = webTablesPage.GetRowCount();
        Assert.That(rowCountAfter, Is.EqualTo(rowCountBefore + 1), "Row count did not increase after add");
        
        Assert.IsTrue(webTablesPage.IsUserPresent(user), $"User {user.FirstName} {user.LastName} did not appear in table");
        
        webTablesPage.DeleteUser(user);
        
        int rowCountAfterDelete = webTablesPage.GetRowCount();
        Assert.That(rowCountAfterDelete, Is.EqualTo(rowCountBefore), "Row count did not decrease after delete");
        
        Assert.IsFalse(webTablesPage.IsUserPresent(user), $"User {user.FirstName} {user.LastName} still present after delete");
    }

    private static IEnumerable<TestCaseData> GetCase3Users()
    {
        var data = JsonHelper.LoadFromFile<Dictionary<string, List<User>>>(TestDataPath);
        var users = data["case3"];
        return users.Select(u => new TestCaseData(u).SetName(u.FirstName));
    }
}