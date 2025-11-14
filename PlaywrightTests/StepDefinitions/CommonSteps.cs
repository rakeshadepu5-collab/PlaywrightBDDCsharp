using Microsoft.Playwright;
using PlaywrightTests.Pages;
using Reqnroll;

namespace PlaywrightTests.StepDefinitions
{
    [Binding]
    public class CommonSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private IPage _page => _scenarioContext.Get<IPage>("page");
        private string _baseUrl => _scenarioContext.Get<string>("baseUrl");

        public CommonSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [Given(@"I am on the nopCommerce home page")]
        public async Task GivenIAmOnTheNopCommerceHomePage()
        {
            var homePage = new HomePage(_page);
            await homePage.GoToAsync(_baseUrl);
            
            // Store the home page in scenario context for reuse
            _scenarioContext.Set(homePage, "homePage");
        }
    }
}

