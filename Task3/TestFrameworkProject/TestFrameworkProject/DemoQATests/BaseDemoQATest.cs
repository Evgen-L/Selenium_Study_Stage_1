using OpenQA.Selenium;
using TaskTwoTestProject.Models;
using TaskTwoTestProject.Utils;

namespace TestFrameworkProject.DemoQATests;

public abstract class BaseDemoQATest
{
    protected IWebDriver Driver => DriverManager.Instance.GetDriver();
    
    [SetUp]
    public void SetUp()
    {
        var settings = JsonHelper.LoadFromFile<Config>(ProjectPathsUtility.GetDataFilePath("config.json")).DriverConfig;
        
        DriverManager.Instance.SetSettings(settings);
        Driver.Navigate().GoToUrl(settings.DriverSettings.HomeUrl);
    }

    [TearDown]
    public void TearDown()
    {
        DriverManager.Instance.QuitDriver();
    }
}