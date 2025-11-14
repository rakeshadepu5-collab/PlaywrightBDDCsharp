using Microsoft.Playwright;
using PlaywrightTests.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightTests.Pages
{
    public class RegisterPage
    {
        private readonly IPage _page;
        public RegisterPage(IPage page) => _page = page;

        private ILocator GenderFemale => _page.Locator("#gender-female");
        private ILocator FirstName => _page.Locator("#FirstName");
        private ILocator LastName => _page.Locator("#LastName");
        private ILocator Email => _page.Locator("#Email");
        private ILocator Password => _page.Locator("#Password");
        private ILocator Confirm => _page.Locator("#ConfirmPassword");
        private ILocator RegisterBtn => _page.Locator("#register-button");
        private ILocator SuccessMsg => _page.Locator(".result");

        public async Task RegisterAsync(string first, string last, string email, string pass)
        {
            await GenderFemale.CheckLoggedAsync(_page, "Selected gender: Female");
            await FirstName.FillLoggedAsync(_page, first, "Entered first name");
            await LastName.FillLoggedAsync(_page, last, "Entered last name");
            await Email.FillLoggedAsync(_page, email, "Entered email");
            await Password.FillLoggedAsync(_page, pass, "Entered password");
            await Confirm.FillLoggedAsync(_page, pass, "Entered confirm password");
            await RegisterBtn.ClickLoggedAsync(_page, "Clicked Register");

        }
        public ILocator SuccessMessage => SuccessMsg;
        public async Task ContinueAsync() => await _page.ClickAsync("a.register-continue-button");

    }
}
