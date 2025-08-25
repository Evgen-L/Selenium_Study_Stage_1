using TaskTwoTestProject.Core;
using TaskTwoTestProject.Models;
using TaskTwoTestProject.Pages;
using TaskTwoTestProject.Utils;

namespace TaskTwoTestProject.SteamTests;

public class SearchGameTest : BaseSteamTest
{
    [Test]
    public void TestSearchGame()
    {
        var testData = JsonHelper.LoadFromFile<TestCase2Data>(
            "C:\\MyData\\Work\\projects\\TQuality\\Task2\\TaskTwoTestProject\\TaskTwoTestProject\\Data\\testdata.json");
        
        
        HomePage homePage = new HomePage(DriverManager.Instance.GetDriver());
        TopSellersPage topSellersPage = new TopSellersPage(DriverManager.Instance.GetDriver());
        TopSellersFilterPage topSellersFilterPage = new TopSellersFilterPage(DriverManager.Instance.GetDriver());
        GameProfilePage gameProfilePage = new GameProfilePage(DriverManager.Instance.GetDriver());
        BannerForm bannerForm = new BannerForm(DriverManager.Instance.GetDriver(), 5);
        
        Assert.IsTrue(homePage.IsLoaded(), "Homepage is not loaded");
        homePage.HoverOnMenuButton(testData.Menu);
        
        
        Assert.IsTrue(homePage.SubMenuPopup.WaitForDisplayed(), "Submenu page is not loaded");
        
        homePage.SubMenuPopup.ClickSubMenuButton(testData.SubMenu);
        Assert.IsTrue(topSellersPage.IsLoaded(), "TopSellers page is not loaded");
        
        topSellersPage.ScrollToMoreButton();
        bannerForm.WaitAndCloseCookiePopup();
        topSellersPage.ClickMoreButton();
        bannerForm.WaitAndCloseCookiePopup();
        
        Assert.IsTrue(topSellersFilterPage.IsLoaded(), "TopSellersFilter page is not loaded");
        foreach (var filter in testData.Filters)
        {
            foreach (var filterValue in filter.Values)
            {
                Assert.IsTrue(topSellersFilterPage.ApplyFilterValue(filter, filterValue), $"Checkbox named: {filterValue} in section {filter.Key} is not selected");
            }
        }
        bannerForm.WaitAndCloseCookiePopup();
        
        int expectedGamesNum = topSellersFilterPage.GetGameCardsNum();
        bannerForm.WaitAndCloseCookiePopup();
        int actualGamesNum = topSellersFilterPage.GetResultsCount();
        
        Assert.AreEqual(actualGamesNum, expectedGamesNum);

        Game expectedGameData = topSellersFilterPage.GetFirstResultGame(); 
        topSellersFilterPage.ClickFirstGame();
        
        Assert.IsTrue(gameProfilePage.IsLoaded(), "Game profile page is not loaded");

        Game actualGameData = gameProfilePage.GetGame();
        
        Assert.AreEqual(actualGameData, expectedGameData);
    }
}