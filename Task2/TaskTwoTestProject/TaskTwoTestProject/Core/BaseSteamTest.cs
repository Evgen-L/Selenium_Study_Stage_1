using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TaskTwoTestProject.Models;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Core;

public abstract class BaseSteamTest
{
    [SetUp]
    public void SetUp()
    {
        var settings = JsonHelper.LoadFromFile<Config>("C:\\MyData\\Work\\projects\\TQuality\\Task2\\TaskTwoTestProject\\TaskTwoTestProject\\Data\\config.json").DriverSettings;
        
        DriverManager.Instance.SetSettings(settings);
        DriverManager.Instance.GetDriver().Navigate().GoToUrl(settings.HomeUrl);
    }

    [TearDown]
    public void TearDown()
    {
        DriverManager.Instance.QuitDriver();
    }
}