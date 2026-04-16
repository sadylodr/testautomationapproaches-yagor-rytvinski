using NUnit.Framework;
using Reqnroll;

namespace TestAutomationApproaches_Yagor_Rytvinski;

[Binding]
public class Steps
{
    private string _currentPage = "";
    private int _cartItemCount = 0;
    private decimal _cartTotal = 0m;

    [Given(@"the user is on the ""(.*)"" page")]
    public void GivenTheUserIsOnThePage(string pageName)
    {
        _currentPage = pageName;
        TestContext.WriteLine($"[LOG]: Navigated to {pageName} page.");
    }

    [Given(@"the user is logged in as ""(.*)""")]
    public void GivenTheUserIsLoggedInAs(string userType)
    {
        TestContext.WriteLine($"[LOG]: User session started as {userType}.");
    }

    [When(@"the user selects the ""(.*)"" category")]
    public void WhenTheUserSelectsTheCategory(string category)
    {
        TestContext.WriteLine($"[LOG]: Category '{category}' selected.");
    }

    [When(@"the user adds ""(.*)"" to the cart")]
    public void WhenTheUserAddsToTheCart(string productName)
    {
        _cartItemCount++;
        _cartTotal += 1500.00m; 
        TestContext.WriteLine($"[LOG]: {productName} added to cart.");
    }

    [Then(@"the shopping cart should contain ""(.*)"" item")]
    public void ThenTheShoppingCartShouldContainItem(int expectedCount)
    {
        Assert.That(_cartItemCount, Is.EqualTo(expectedCount), 
            $"Expected {expectedCount} items but found {_cartItemCount}."); 
    }

    [Then(@"the cart total should reflect the price of ""(.*)""")]
    public void ThenTheCartTotalShouldReflectThePriceOf(string productName)
    {
        decimal expectedPrice = 1500.00m;
        Assert.That(_cartTotal, Is.EqualTo(expectedPrice), 
            $"Price mismatch for {productName} in the cart.");
    }
}