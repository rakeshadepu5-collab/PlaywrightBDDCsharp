using Microsoft.Playwright;
using System.Threading.Tasks;

namespace PlaywrightTests.Utils
{
    public static class PlaywrightLoggingExtensions
    {
        public static async Task GotoLoggedAsync(this IPage page, string url, string? description = null)
        {
            await page.GotoAsync(url);
            await Logger.InfoWithScreenshotAsync(page, description ?? $"Navigated to {url}");
        }

        public static async Task ClickLoggedAsync(this ILocator locator, IPage page, string actionDescription)
        {
            await locator.ClickAsync();
            await Logger.InfoWithScreenshotAsync(page, actionDescription);
        }

        public static async Task FillLoggedAsync(this ILocator locator, IPage page, string value, string fieldDescription)
        {
            await locator.FillAsync(value);
            await Logger.InfoWithScreenshotAsync(page, $"{fieldDescription}: {value}");
        }

        public static async Task TypeLoggedAsync(this ILocator locator, IPage page, string value, string fieldDescription)
        {
            await locator.TypeAsync(value);
            await Logger.InfoWithScreenshotAsync(page, $"{fieldDescription}: {value}");
        }

        public static async Task CheckLoggedAsync(this ILocator locator, IPage page, string description)
        {
            await locator.CheckAsync();
            await Logger.InfoWithScreenshotAsync(page, description);
        }

        public static async Task SelectOptionLoggedAsync(this ILocator locator, IPage page, string value, string fieldDescription)
        {
            await locator.SelectOptionAsync(value);
            await Logger.InfoWithScreenshotAsync(page, $"{fieldDescription}: {value}");
        }
    }
}


