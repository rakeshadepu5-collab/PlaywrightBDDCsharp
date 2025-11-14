using Microsoft.Playwright;
using PlaywrightTests.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightTests.Pages
{
    public class HomePage
    {
        private readonly IPage _page;
        public HomePage (IPage page) => _page = page;
        private ILocator RegisterLink => _page.Locator("a.ico-register");
        private ILocator LoginLink => _page.Locator("a.ico-login");
        private ILocator SearchInput => _page.Locator("#small-searchterms");
        private ILocator SearchButton => _page.Locator("button.search-box-button");
        public async Task GoToAsync(string baseUrl)
        {
            await _page.GotoLoggedAsync(baseUrl);
        }
        public async Task OpenRegisterAsync()
        {
            await RegisterLink.ClickLoggedAsync(_page, "Opened Register");
        }
        public async Task OpenLoginAsync()
        {
            await LoginLink.ClickLoggedAsync(_page, "Opened Login");
        }

        //Performs a search from the header and returns the search results page object
        public async Task<SearchResultsPage> SearchAsync(string query)
        {
            await SearchInput.FillLoggedAsync(_page, query, "Entered search");
            await SearchButton.ClickLoggedAsync(_page, "Clicked search");
            
            // Wait for navigation to search results page
            await _page.WaitForURLAsync("**/search?q=**", new PageWaitForURLOptions { Timeout = 10000 });
            
            // Wait a moment for products to render
            await _page.WaitForTimeoutAsync(1000);
            
            return new SearchResultsPage(_page);
        }

    }
}
