using TaskTwoTestProject.Core;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.SteamTests
{
    [TestFixture]
    public class PlayersStatsTest : BaseSteamTest
    {
        [Test]
        public void IsUsersInGameLessOnlineUsers()
        {
            HomePage homePage = new HomePage(DriverManager.Instance.GetDriver());
            AboutPage aboutPage = new AboutPage(DriverManager.Instance.GetDriver());
            StorePage storePage = new StorePage(DriverManager.Instance.GetDriver());
            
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
    }
}