using Microsoft.Playwright;
using PlaywrightDemo.Pages;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Starting SauceDemo Automation");

        using var playwright = await Playwright.CreateAsync();

        await using var browser =
            await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false,
                    SlowMo = 1000
                });

        var page = await browser.NewPageAsync();

        try
        {
            // LOGIN
            Console.WriteLine("Executing LoginPage");

            var loginPage = new LoginPage(page);
            await loginPage.Login();

            Console.WriteLine("Login Page Completed");


            // CART
            Console.WriteLine("Executing CartPage");

            var cartPage = new CartPage(page);
            await cartPage.ValidateCart();

            Console.WriteLine("Cart Page Completed");
           


            // CHECKOUT
            Console.WriteLine("Executing CheckoutPage");

            var checkoutPage = new CheckoutPage(page);
            await checkoutPage.CompleteCheckout();

            Console.WriteLine("Checkout Page Completed");


            Console.WriteLine("SauceDemo Assessment Completed Successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERROR: {ex.Message}");
        }

        await page.WaitForTimeoutAsync(5000);

        await browser.CloseAsync();
    }
}