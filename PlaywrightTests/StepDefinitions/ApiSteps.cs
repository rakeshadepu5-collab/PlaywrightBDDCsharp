using NUnit.Framework;
using PlaywrightTests.Utils;
using Reqnroll;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;

namespace PlaywrightTests.StepDefinitions
{
    [Binding]
    public class ApiSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly ApiHelper _apiHelper;

        public ApiSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            _apiHelper = new ApiHelper();
            _scenarioContext.Set(_apiHelper, "ApiHelper");
        }

        #region Setup Steps

        [Given(@"I set the API base URL to ""(.*)""")]
        [When(@"I set the API base URL to ""(.*)""")]
        public void GivenISetTheAPIBaseURLTo(string baseUrl)
        {
            _apiHelper.SetBaseUrl(baseUrl);
        }

        [Given(@"I set request header ""(.*)"" to ""(.*)""")]
        [When(@"I set request header ""(.*)"" to ""(.*)""")]
        public void GivenISetRequestHeaderTo(string headerName, string headerValue)
        {
            var value = _apiHelper.ReplaceVariables(headerValue);
            _apiHelper.SetHeader(headerName, value);
        }

        [Given(@"I set query parameter ""(.*)"" to ""(.*)""")]
        [When(@"I set query parameter ""(.*)"" to ""(.*)""")]
        public void GivenISetQueryParameterTo(string paramName, string paramValue)
        {
            var value = _apiHelper.ReplaceVariables(paramValue);
            _apiHelper.SetQueryParam(paramName, value);
        }

        [Given(@"I set request body to:")]
        [When(@"I set request body to:")]
        public void GivenISetRequestBodyTo(string body)
        {
            var processedBody = _apiHelper.ReplaceVariables(body);
            _apiHelper.SetRequestBody(processedBody);
        }

        [Given(@"I set request body from file ""(.*)""")]
        [When(@"I set request body from file ""(.*)""")]
        public void GivenISetRequestBodyFromFile(string filePath)
        {
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), filePath);
            _apiHelper.SetRequestBodyFromFile(fullPath);
        }

        [Given(@"I set request body from table:")]
        [When(@"I set request body from table:")]
        public void GivenISetRequestBodyFromTable(Table table)
        {
            var jsonObject = new JObject();
            foreach (var row in table.Rows)
            {
                var key = row["Key"];
                var value = row["Value"];
                var processedValue = _apiHelper.ReplaceVariables(value);
                
                // Try to parse as JSON first, otherwise treat as string
                try
                {
                    jsonObject[key] = JToken.Parse(processedValue);
                }
                catch
                {
                    jsonObject[key] = processedValue;
                }
            }
            _apiHelper.SetRequestBodyFromObject(jsonObject);
        }

        #endregion

        #region Request Steps

        [When(@"I send a ""(.*)"" request to ""(.*)""")]
        public async Task WhenISendARequestTo(string method, string endpoint)
        {
            var processedEndpoint = _apiHelper.ReplaceVariables(endpoint);
            await _apiHelper.SendRequestAsync(method, processedEndpoint);
        }

        #endregion

        #region Response Status Validation

        [Then(@"the response status code should be (.*)")]
        public void ThenTheResponseStatusCodeShouldBe(int expectedStatusCode)
        {
            var actualStatusCode = _apiHelper.GetStatusCode();
            Assert.That(actualStatusCode, Is.EqualTo(expectedStatusCode),
                $"Expected status code {expectedStatusCode} but got {actualStatusCode}");
        }

        [Then(@"the response status code should not be (.*)")]
        public void ThenTheResponseStatusCodeShouldNotBe(int statusCode)
        {
            var actualStatusCode = _apiHelper.GetStatusCode();
            Assert.That(actualStatusCode, Is.Not.EqualTo(statusCode));
        }

        [Then(@"the response status code should be between (.*) and (.*)")]
        public void ThenTheResponseStatusCodeShouldBeBetween(int min, int max)
        {
            var statusCode = _apiHelper.GetStatusCode();
            Assert.That(statusCode, Is.GreaterThanOrEqualTo(min).And.LessThanOrEqualTo(max));
        }

        #endregion

        #region Response Body Validation

        [Then(@"the response body should contain ""(.*)""")]
        public void ThenTheResponseBodyShouldContain(string expectedText)
        {
            var contains = _apiHelper.ResponseBodyContains(expectedText);
            Assert.That(contains, Is.True, 
                $"Response body does not contain '{expectedText}'.\nActual body: {_apiHelper.GetResponseBody()}");
        }

        [Then(@"the response body should not contain ""(.*)""")]
        public void ThenTheResponseBodyShouldNotContain(string text)
        {
            var contains = _apiHelper.ResponseBodyContains(text);
            Assert.That(contains, Is.False, 
                $"Response body should not contain '{text}' but it does");
        }

        [Then(@"the response body should be empty")]
        public void ThenTheResponseBodyShouldBeEmpty()
        {
            var body = _apiHelper.GetResponseBody();
            Assert.That(string.IsNullOrEmpty(body), Is.True, "Response body should be empty");
        }

        [Then(@"the response body should not be empty")]
        public void ThenTheResponseBodyShouldNotBeEmpty()
        {
            var body = _apiHelper.GetResponseBody();
            Assert.That(string.IsNullOrEmpty(body), Is.False, "Response body should not be empty");
        }

        [Then(@"the response body should match regex ""(.*)""")]
        public void ThenTheResponseBodyShouldMatchRegex(string pattern)
        {
            var body = _apiHelper.GetResponseBody();
            var regex = new Regex(pattern);
            Assert.That(regex.IsMatch(body), Is.True, 
                $"Response body does not match regex pattern '{pattern}'");
        }

        #endregion

        #region JSON Path Validation

        [Then(@"the response JSON should have ""(.*)""")]
        public void ThenTheResponseJSONShouldHave(string jsonPath)
        {
            var exists = _apiHelper.ResponseBodyJsonPathExists(jsonPath);
            Assert.That(exists, Is.True, 
                $"JSON path '{jsonPath}' does not exist in response");
        }

        [Then(@"the response JSON should not have ""(.*)""")]
        public void ThenTheResponseJSONShouldNotHave(string jsonPath)
        {
            var exists = _apiHelper.ResponseBodyJsonPathExists(jsonPath);
            Assert.That(exists, Is.False, 
                $"JSON path '{jsonPath}' should not exist in response but it does");
        }

        [Then(@"the response JSON at ""(.*)"" should be ""(.*)""")]
        public void ThenTheResponseJSONAtShouldBe(string jsonPath, string expectedValue)
        {
            var actualValue = _apiHelper.GetResponseBodyJsonPathValue(jsonPath);
            var processedExpectedValue = _apiHelper.ReplaceVariables(expectedValue);
            Assert.That(actualValue, Is.EqualTo(processedExpectedValue),
                $"Expected value at '{jsonPath}' to be '{processedExpectedValue}' but got '{actualValue}'");
        }

        [Then(@"the response JSON at ""(.*)"" should contain ""(.*)""")]
        public void ThenTheResponseJSONAtShouldContain(string jsonPath, string expectedText)
        {
            var actualValue = _apiHelper.GetResponseBodyJsonPathValue(jsonPath);
            Assert.That(actualValue, Does.Contain(expectedText),
                $"Value at '{jsonPath}' does not contain '{expectedText}'. Actual: '{actualValue}'");
        }

        [Then(@"the response JSON at ""(.*)"" should match regex ""(.*)""")]
        public void ThenTheResponseJSONAtShouldMatchRegex(string jsonPath, string pattern)
        {
            var value = _apiHelper.GetResponseBodyJsonPathValue(jsonPath);
            var regex = new Regex(pattern);
            Assert.That(regex.IsMatch(value), Is.True,
                $"Value at '{jsonPath}' does not match regex pattern '{pattern}'. Value: '{value}'");
        }

        [Then(@"the response JSON at ""(.*)"" should be greater than (.*)")]
        public void ThenTheResponseJSONAtShouldBeGreaterThan(string jsonPath, int expectedValue)
        {
            var value = _apiHelper.GetResponseBodyJsonPathValue(jsonPath);
            var numericValue = int.Parse(value);
            Assert.That(numericValue, Is.GreaterThan(expectedValue));
        }

        [Then(@"the response JSON at ""(.*)"" should be less than (.*)")]
        public void ThenTheResponseJSONAtShouldBeLessThan(string jsonPath, int expectedValue)
        {
            var value = _apiHelper.GetResponseBodyJsonPathValue(jsonPath);
            var numericValue = int.Parse(value);
            Assert.That(numericValue, Is.LessThan(expectedValue));
        }

        [Then(@"the response JSON at ""(.*)"" should be null")]
        public void ThenTheResponseJSONAtShouldBeNull(string jsonPath)
        {
            var value = _apiHelper.GetResponseBodyJsonPathValue(jsonPath);
            Assert.That(string.IsNullOrEmpty(value), Is.True);
        }

        [Then(@"the response JSON at ""(.*)"" should not be null")]
        public void ThenTheResponseJSONAtShouldNotBeNull(string jsonPath)
        {
            var value = _apiHelper.GetResponseBodyJsonPathValue(jsonPath);
            Assert.That(string.IsNullOrEmpty(value), Is.False);
        }

        #endregion

        #region Array Validation

        [Then(@"the response JSON array should have (.*) items")]
        public void ThenTheResponseJSONArrayShouldHaveItems(int expectedCount)
        {
            var array = _apiHelper.GetResponseBodyAsJsonArray();
            Assert.That(array.Count, Is.EqualTo(expectedCount),
                $"Expected {expectedCount} items but got {array.Count}");
        }

        [Then(@"the response JSON array should not be empty")]
        public void ThenTheResponseJSONArrayShouldNotBeEmpty()
        {
            var array = _apiHelper.GetResponseBodyAsJsonArray();
            Assert.That(array.Count, Is.GreaterThan(0), "Array should not be empty");
        }

        [Then(@"the response JSON array should be empty")]
        public void ThenTheResponseJSONArrayShouldBeEmpty()
        {
            var array = _apiHelper.GetResponseBodyAsJsonArray();
            Assert.That(array.Count, Is.EqualTo(0), "Array should be empty");
        }

        [Then(@"the response JSON array at ""(.*)"" should have (.*) items")]
        public void ThenTheResponseJSONArrayAtShouldHaveItems(string jsonPath, int expectedCount)
        {
            var json = _apiHelper.GetResponseBodyAsJson();
            var array = (JArray)json.SelectToken(jsonPath);
            Assert.That(array.Count, Is.EqualTo(expectedCount));
        }

        #endregion

        #region Response Header Validation

        [Then(@"the response header ""(.*)"" should be ""(.*)""")]
        public void ThenTheResponseHeaderShouldBe(string headerName, string expectedValue)
        {
            var actualValue = _apiHelper.GetResponseHeader(headerName);
            Assert.That(actualValue, Is.EqualTo(expectedValue),
                $"Expected header '{headerName}' to be '{expectedValue}' but got '{actualValue}'");
        }

        [Then(@"the response header ""(.*)"" should contain ""(.*)""")]
        public void ThenTheResponseHeaderShouldContain(string headerName, string expectedText)
        {
            var actualValue = _apiHelper.GetResponseHeader(headerName);
            Assert.That(actualValue, Does.Contain(expectedText));
        }

        [Then(@"the response header ""(.*)"" should exist")]
        public void ThenTheResponseHeaderShouldExist(string headerName)
        {
            var value = _apiHelper.GetResponseHeader(headerName);
            Assert.That(string.IsNullOrEmpty(value), Is.False,
                $"Response header '{headerName}' does not exist");
        }

        #endregion

        #region Schema Validation

        [Then(@"the response should match JSON schema ""(.*)""")]
        public void ThenTheResponseShouldMatchJSONSchema(string schemaFilePath)
        {
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), schemaFilePath);
            var isValid = _apiHelper.ValidateJsonSchema(fullPath);
            Assert.That(isValid, Is.True, "Response does not match the JSON schema");
        }

        #endregion

        #region Value Storage and Reuse

        [When(@"I save the response JSON at ""(.*)"" as ""(.*)""")]
        [Then(@"I save the response JSON at ""(.*)"" as ""(.*)""")]
        public void WhenISaveTheResponseJSONAtAs(string jsonPath, string variableName)
        {
            _apiHelper.SaveJsonPathValue(variableName, jsonPath);
        }

        [Then(@"I print the response body")]
        public void ThenIPrintTheResponseBody()
        {
            Console.WriteLine("Response Body:");
            Console.WriteLine(_apiHelper.GetResponseBody());
        }

        [Then(@"I print the saved variable ""(.*)""")]
        public void ThenIPrintTheSavedVariable(string variableName)
        {
            var value = _apiHelper.GetSavedValue(variableName);
            Console.WriteLine($"{variableName}: {value}");
        }

        #endregion

        #region Cleanup

        [Given(@"I clear all API request data")]
        [When(@"I clear all API request data")]
        public void GivenIClearAllAPIRequestData()
        {
            _apiHelper.ResetAll();
        }

        #endregion
    }
}

