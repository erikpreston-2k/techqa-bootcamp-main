using NUnit.Framework;
using static RestAssured.Dsl;

namespace PixelVault.IntegrationTests.Exercises;

[TestFixture]
public class Exercises02 : CatalogApiTestBase
{
    /*
     * The three tests below call the same endpoint ({CatalogBaseUrl}/games/[gameId])
     * with a different game id, and verify the stock status of that game.
     * They only differ in the game id and the expected stock status.
     */
    [Test]
    public void GetGame6_VerifyStockStatus_ShouldBeOutOfStock()
    {
        Given()
            .PathParam("gameId", 6)
            .When()
            .Get($"{CatalogBaseUrl}/games/[gameId]")
            .Then()
            .AssertThat()
            .Body("$.stockStatus", NHamcrest.Is.EqualTo("OutOfStock"));
    }

    [Test]
    public void GetGame12_VerifyStockStatus_ShouldBeLowStock()
    {
        Given()
            .PathParam("gameId", 12)
            .When()
            .Get($"{CatalogBaseUrl}/games/[gameId]")
            .Then()
            .AssertThat()
            .Body("$.stockStatus", NHamcrest.Is.EqualTo("LowStock"));
    }

    [Test]
    public void GetGame20_VerifyStockStatus_ShouldBePreOrder()
    {
        Given()
            .PathParam("gameId", 20)
            .When()
            .Get($"{CatalogBaseUrl}/games/[gameId]")
            .Then()
            .AssertThat()
            .Body("$.stockStatus", NHamcrest.Is.EqualTo("PreOrder"));
    }

    /*
     * TODO: refactor the three tests above into a single parameterized test using [TestCase].
     * The test method should take the game id and the expected stock status as parameters.
     * Give every test case a readable name using TestName.
     */

    [TestCase(6, "OutOfStock", TestName = "TC: Game ID: 6 and Stock Status: Out of Stock")]
    [TestCase(12, "LowStock", TestName = "TC: Game ID: 12 and Stock Status: Low Stock")]
    [TestCase(20, "PreOrder", TestName = "TC: Game ID: 20 and Stock Status: PreOrder")]
    public void CheckStockStatusWithGameID_TC(int gameID, string stockStatus)
    {
        Given()
            .When()
            .Get($"{CatalogBaseUrl}/games/{gameID}")
            .Then()
            .AssertThat()
            .Body("$.stockStatus", NHamcrest.Is.EqualTo(stockStatus));
    }

    /*
     * TODO: refactor the three tests above into a single parameterized test using [TestCaseSource].
     * Create a private static method named GameIdAndExpectedStockStatus that returns an IEnumerable<TestCaseData>,
     * with one TestCaseData object per test case. Give every test case a readable name using SetName().
     */

    [Test, TestCaseSource(nameof(GameIDAndStockStatus))]
    public void CheckStockStatusWithGameID_TCS(int gameID, string stockStatus)
    {
        Given()
            .PathParam("gameId", gameID)
            .When()
            .Get($"{CatalogBaseUrl}/games/[gameId]")
            .Then()
            .AssertThat()
            .Body("$.stockStatus", NHamcrest.Is.EqualTo(stockStatus));
    }
    
    private static IEnumerable<TestCaseData> GameIDAndStockStatus()
    {
        yield return new TestCaseData(6, "OutOfStock").SetName("TCS: Game ID: 6 and Stock Status: Out of Stock");
        yield return new TestCaseData(12, "LowStock").SetName("TCS: Game ID: 12 and Stock Status: Low Stock");
        yield return new TestCaseData(20, "PreOrder").SetName("TCS: Game ID: 20 and Stock Status: PreOrder");
    }
}
