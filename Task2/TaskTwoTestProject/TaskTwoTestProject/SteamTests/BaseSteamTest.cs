using TaskTwoTestProject.Models;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.Core;

public abstract class BaseSteamTest
{
    [SetUp]
    public void SetUp()
    {
        var settings = JsonHelper.LoadFromFile<Config>(ProjectPathsUtility.GetDataFilePath("config.json")).DriverConfig;
        
        DriverManager.Instance.SetSettings(settings);
        DriverManager.Instance.GetDriver().Navigate().GoToUrl(settings.DriverSettings.HomeUrl);
    }

    [TearDown]
    public void TearDown()
    {
        DriverManager.Instance.QuitDriver();
    }
}