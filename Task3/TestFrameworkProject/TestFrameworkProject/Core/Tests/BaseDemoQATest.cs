using TestFrameworkProject.Core.Driver;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.Core.Tests;

public abstract class BaseDemoQATest
{
    [SetUp]
    public void SetUp()
    {
        Logger.StartTest(TestContext.CurrentContext.Test.Name);
        DriverManager.Instance.GoToHome();
    }

    [TearDown]
    public void TearDown()
    {
        DriverManager.Instance.QuitDriver();
        var passed = TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Passed;
        if (!passed)
            Logger.Error($"Test failed: {TestContext.CurrentContext.Result.Message}");
        Logger.EndTest(TestContext.CurrentContext.Test.Name, passed);
    }
}