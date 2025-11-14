using Microsoft.Playwright;
using PlaywrightTests.Pages;
using PlaywrightTests.Utils;
using Reqnroll;
using NUnit.Framework;

namespace PlaywrightTests.StepDefinitions
{
    [Binding]
    public class AuthenticationSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private IPage _page => _scenarioContext.Get<IPage>("page");
        private string _baseUrl => _scenarioContext.Get<string>("baseUrl");
        private HomePage _homePage;
        private RegisterPage _registerPage;
        private LoginPage _loginPage;
        private string _generatedEmail;
        private string _generatedPassword;
        private Creds _savedCredentials;

        public AuthenticationSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [Given(@"a registered user exists")]
        public async Task GivenARegisteredUserExists()
        {
            _savedCredentials = await CredentialStore.LoadAsync();
            Assert.That(_savedCredentials, Is.Not.Null, "No saved credentials found. Run the registration scenario first.");
        }

        [When(@"I open the registration page")]
        public async Task WhenIOpenTheRegistrationPage()
        {
            _homePage = _scenarioContext.Get<HomePage>("homePage");
            await _homePage.OpenRegisterAsync();
            _registerPage = new RegisterPage(_page);
        }

        [When(@"I open the login page")]
        public async Task WhenIOpenTheLoginPage()
        {
            _homePage = _scenarioContext.Get<HomePage>("homePage");
            await _homePage.OpenLoginAsync();
            _loginPage = new LoginPage(_page);
        }

        [When(@"I register with the following details:")]
        public async Task WhenIRegisterWithTheFollowingDetails(Table table)
        {
            var firstName = table.Rows[0]["Value"];
            var lastName = table.Rows[1]["Value"];
            _generatedPassword = table.Rows[2]["Value"];
            _generatedEmail = Faker.RandomEmail();

            await _registerPage.RegisterAsync(firstName, lastName, _generatedEmail, _generatedPassword);
        }

        [When(@"I register with the saved email and password")]
        public async Task WhenIRegisterWithTheSavedEmailAndPassword()
        {
            await _registerPage.RegisterAsync("Heba", "QA", _savedCredentials.Email, _savedCredentials.Password);
        }

        [When(@"I login with the saved credentials")]
        public async Task WhenILoginWithTheSavedCredentials()
        {
            await _loginPage.LoginAsync(_savedCredentials.Email, _savedCredentials.Password);
        }

        [When(@"I login with the saved email and wrong password")]
        public async Task WhenILoginWithTheSavedEmailAndWrongPassword()
        {
            var wrongPassword = _savedCredentials.Password + "XYZ";
            await _loginPage.LoginAsync(_savedCredentials.Email, wrongPassword);
        }

        [When(@"I login with empty email and password")]
        public async Task WhenILoginWithEmptyEmailAndPassword()
        {
            await _loginPage.LoginAsync("", "");
        }

        [When(@"I click continue after registration")]
        public async Task WhenIClickContinueAfterRegistration()
        {
            await _registerPage.ContinueAsync();
        }

        [Then(@"I should see the success message ""(.*)""")]
        public async Task ThenIShouldSeeTheSuccessMessage(string expectedMessage)
        {
            await Assertions.Expect(_registerPage.SuccessMessage).ToContainTextAsync(expectedMessage);
        }

        [Then(@"I should see the ""(.*)"" link visible")]
        public async Task ThenIShouldSeeTheLinkVisible(string linkText)
        {
            var myAccountLink = _page.Locator("a.ico-account");
            await Assertions.Expect(myAccountLink).ToBeVisibleAsync();
        }

        [Then(@"the ""(.*)"" link should not be visible")]
        public async Task ThenTheLinkShouldNotBeVisible(string linkText)
        {
            var isVisible = await _loginPage.IsMyAccountVisibleAsync();
            Assert.That(isVisible, Is.False, $"'{linkText}' should not be visible after failed login");
        }

        [Then(@"the user credentials should be saved for future tests")]
        public async Task ThenTheUserCredentialsShouldBeSavedForFutureTests()
        {
            await CredentialStore.SaveAsync(_generatedEmail, _generatedPassword);
        }

        [Then(@"the login should succeed")]
        public async Task ThenTheLoginShouldSucceed()
        {
            var isVisible = await _loginPage.IsMyAccountVisibleAsync();
            Assert.That(isVisible, Is.True, "Login failed: 'My account' link not visible");
        }

        [Then(@"I should see a login error message")]
        public async Task ThenIShouldSeeALoginErrorMessage()
        {
            var isErrorVisible = await _loginPage.IsErrorVisibleAsync();
            Assert.That(isErrorVisible, Is.True, "Expected login error to be visible");
        }

        [Then(@"the error message should contain ""(.*)""")]
        public async Task ThenTheErrorMessageShouldContain(string expectedText)
        {
            var errorText = await _loginPage.GetErrorTextAsync();
            Assert.That(errorText, Does.Contain(expectedText), $"Expected error to contain: {expectedText}");
        }

        [Then(@"I should see a validation error message")]
        public async Task ThenIShouldSeeAValidationErrorMessage()
        {
            var error = _page.Locator(".message-error.validation-summary-errors");
            await Assertions.Expect(error).ToBeVisibleAsync();
        }

        [Then(@"I should see an email validation error")]
        public async Task ThenIShouldSeeAnEmailValidationError()
        {
            var emailError = _page.Locator("#Email-error");
            await Assertions.Expect(emailError).ToBeVisibleAsync();
        }

        [Then(@"the email error should contain ""(.*)""")]
        public async Task ThenTheEmailErrorShouldContain(string expectedText)
        {
            var emailError = _page.Locator("#Email-error");
            var errorText = await emailError.InnerTextAsync();
            Assert.That(errorText, Does.Contain(expectedText));
        }
    }
}

