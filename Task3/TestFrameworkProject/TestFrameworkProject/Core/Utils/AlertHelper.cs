using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace TaskTwoTestProject.Utils;

public static class AlertHelper
{
    private static IWebDriver Driver => DriverManager.Instance.GetDriver();
    
        public static bool IsAlertPresent(TimeSpan? timeout = null)
        {
            try
            {
                WaitForAlertToBePresent(timeout);
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }
        
        public static IAlert WaitForAlertToBePresent(TimeSpan? timeout = null)
        {
            var wait = new WebDriverWait(Driver, timeout ?? TimeSpan.FromSeconds(10));
            return wait.Until(ExpectedConditions.AlertIsPresent());
        }
        
        public static string GetAlertText()
        {
            return Driver.SwitchTo().Alert().Text;
        }
        
        public static void AcceptAlert()
        {
            Driver.SwitchTo().Alert().Accept();
        }
        
        public static void DismissAlert()
        {
            Driver.SwitchTo().Alert().Dismiss();
        }
        
        public static void SendKeysToAlertAndAccept(string text)
        {
            IAlert alert = Driver.SwitchTo().Alert();
            alert.SendKeys(text); 
            alert.Accept();       
        }
        
        public static void SendKeysToAlert(string text)
        {
            Driver.SwitchTo().Alert().SendKeys(text);
        }
}