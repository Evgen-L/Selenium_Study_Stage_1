using TestFrameworkProject.Core.Extensions;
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
        var homePage = new HomePage();
        var leftMenu = new LeftMenu();
        var elementsSectionPage = new ElementsSectionPage();
        var webTablesPage = new WebTablesPage();
        var registrationForm = new RegistrationForm();

        Logger.Info($"Starting test for user: {user.FirstName} {user.LastName}");

        Assert.That(homePage.WaitForDisplay(), Is.True, "Home page did not load");

        Logger.Step(1, "Clicking 'Elements' card");
        homePage.ClickOnCard(CardName.Elements.GetDescription());
        Assert.That(elementsSectionPage.WaitForDisplay(), Is.True, "Elements section did not load");

        Logger.Step(2, "Clicking 'Web Tables' in left menu");
        leftMenu.ClickMenuItem(MenuName.WebTables.GetDescription());
        Assert.That(webTablesPage.WaitForDisplay(), Is.True, "Web Tables page did not load");

        Logger.Step(3, "Clicking 'Add' button");
        webTablesPage.ClickAddButton();
        Assert.That(registrationForm.WaitForDisplay(), Is.True, "Registration form did not open");

        Logger.Step(4, "Filling registration form");
        registrationForm.EnterUserData(user);
        registrationForm.ClickSubmitForm();
        Assert.Multiple(() =>
        {
            Assert.That(registrationForm.WaitForDisappear(), Is.True, "Registration form did not close");
            Assert.That(webTablesPage.WaitForUserAppear(user), Is.True,
                $"User {user.FirstName} {user.LastName} did not appear in table");
        });

        var rowCountBeforeDelete = webTablesPage.GetRowCount();

        Logger.Step(5, "Deleting user");
        webTablesPage.DeleteUser(user);
        var rowCountAfterDelete = webTablesPage.GetRowCount();

        Assert.Multiple(() =>
        {
            Assert.That(webTablesPage.WaitForUserDisappear(user), Is.True,
                $"User {user.FirstName} {user.LastName} still present after delete");
            Assert.That(rowCountAfterDelete, Is.EqualTo(rowCountBeforeDelete - 1),
                "Row count did not return to initial after delete");
        });
    }

    private static IEnumerable<TestCaseData> GetCase3Users()
    {
        var users = TestDataManager.GetTestData().WebTables.Users;
        return users.Select(u => new TestCaseData(u).SetName(u.FirstName));
    }
}