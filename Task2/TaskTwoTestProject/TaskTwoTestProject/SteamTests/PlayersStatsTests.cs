using OpenQA.Selenium;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.SteamTests
{
    [TestFixture]
    public class PlayersStatsTests
    {
#pragma warning disable NUnit1032
        private IWebDriver _driver;
#pragma warning restore NUnit1032
        
        [SetUp]
        public void SetUp()
        {
            _driver = DriverManager.Instance.GetDriver();
            _driver.Navigate().GoToUrl("https://store.steampowered.com/");
        }
        

        [Test]
        public void IsUsersInGame_Less_OnlineUsers()
        {
            HomePage homePage = new HomePage(_driver);
            AboutPage aboutPage = new AboutPage(_driver);
            StorePage storePage = new StorePage(_driver);
            
            Assert.IsTrue(homePage.IsLoaded(), "Home page did not load");
            homePage.ClickAbout();

            Assert.IsTrue(aboutPage.IsLoaded(), "About page did not load");
            var online = aboutPage.GetUsersInOnline();
            var inGame = aboutPage.GetUsersInGame();
            Assert.That(online, Is.GreaterThan(inGame),
                $"Players online ({online}) were not greater than players in game ({inGame})");
            
            aboutPage.ClickStoreButton();
            Assert.IsTrue(storePage.IsLoaded(), "Store page did not load");
        }
        
        [TearDown]
        public void TearDown()
        {
            DriverManager.Instance.QuitDriver();
        }
    }
}