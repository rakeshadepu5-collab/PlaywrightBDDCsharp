using Microsoft.Playwright;
using PlaywrightTests.Pages;
using PlaywrightTests.Utils;
using Reqnroll;
using NUnit.Framework;

namespace PlaywrightTests.StepDefinitions
{
    [Binding]
    public class ProductSearchSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private IPage _page => _scenarioContext.Get<IPage>("page");
        private string _baseUrl => _scenarioContext.Get<string>("baseUrl");
        private HomePage _homePage;
        private SearchResultsPage _searchResultsPage;

        public ProductSearchSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [When(@"I search for ""(.*)""")]
        public async Task WhenISearchFor(string searchTerm)
        {
            _homePage = _scenarioContext.Get<HomePage>("homePage");
            _searchResultsPage = await _homePage.SearchAsync(searchTerm);
        }

        [When(@"I search for an empty query")]
        public async Task WhenISearchForAnEmptyQuery()
        {
            _homePage = _scenarioContext.Get<HomePage>("homePage");
            _searchResultsPage = await _homePage.SearchAsync("");
        }

        [Then(@"I should see the product ""(.*)"" in the results")]
        public async Task ThenIShouldSeeTheProductInTheResults(string productName)
        {
            await Assertions.Expect(_searchResultsPage.ProductTitles).ToContainTextAsync(new[] { productName });
        }

        [Then(@"the product should be present in the search results")]
        public async Task ThenTheProductShouldBePresentInTheSearchResults()
        {
            var count = await _searchResultsPage.ProductCards.CountAsync();
            Assert.That(count, Is.GreaterThan(0), "No products found in search results");
        }

        [Then(@"I should see (.*) products in the results")]
        public async Task ThenIShouldSeeProductsInTheResults(int expectedCount)
        {
            var actualCount = await _searchResultsPage.ProductCards.CountAsync();
            Assert.That(actualCount, Is.EqualTo(expectedCount), $"Expected {expectedCount} products, but found {actualCount}");
        }

        [Then(@"I should see a search validation error message")]
        public async Task ThenIShouldSeeASearchValidationErrorMessage()
        {
            var validation = _page.Locator("#small-searchterms ~ span.field-validation-error");
            await Assertions.Expect(validation).ToBeVisibleAsync();
        }
    }
}

