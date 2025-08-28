using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQATests;

public abstract class BaseDemoQATest
{
    
    [SetUp]
    public void SetUp()
    {
        DriverManager.Instance.GoToHome();
    }

    [TearDown]
    public void TearDown()
    {
        DriverManager.Instance.QuitDriver();
    }
}