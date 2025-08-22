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
    
    public void WaitAndCloseCookiePopup()
    {
        var driver = DriverManager.Instance.GetDriver();
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

        
        try
        {
            var popup = wait.Until(drv => drv.FindElement(By.Id("cookiePrefPopup")));

            if (popup.Displayed)
            {
                var button = driver.FindElement(By.Id("acceptAllButton"));
                button.Click();
            }
            
        }
        catch (WebDriverTimeoutException)
        {
            
        }
        catch (NoSuchElementException)
        {
            
        }
    }

    [TearDown]
    public void TearDown()
    {
        DriverManager.Instance.QuitDriver();
    }
}