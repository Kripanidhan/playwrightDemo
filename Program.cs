using Microsoft.Playwright;

using var pw = await Playwright.CreateAsync();
await using var browser = await pw.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
{
    Headless = false
});

var context = await browser.NewContextAsync(new BrowserNewContextOptions
{
    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36"
});

var page = await context.NewPageAsync();
await page.GotoAsync("https://bing.com");
for (int i = 0; i < 3; i++)
{
    await page.Locator("id=sb_form_q").ClearAsync();
    await page.WaitForTimeoutAsync(3000);
    await page.Locator("id=sb_form_q").FillAsync(i+"Campos");
    await page.WaitForTimeoutAsync(3000);
    await page.Locator("id=sb_form_q").PressAsync("Enter");
    await page.WaitForTimeoutAsync(3000);
}
await page.ScreenshotAsync(new() { Path = "screenshot.png" });
var title = await page.TitleAsync();
browser.CloseAsync();
Console.WriteLine(title);

