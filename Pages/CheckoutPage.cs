using Microsoft.Playwright;

namespace PlaywrightDemo.Pages;

public class CheckoutPage
{
    private readonly IPage _page;

    public CheckoutPage(IPage page)
    {
        _page = page;
    }

    public async Task CompleteCheckout()
    {
        // Verify Current URL
        Console.WriteLine($"Current URL = {_page.Url}");

        // Click Checkout
        await _page.Locator("#checkout").ClickAsync();

        Console.WriteLine("Checkout Page Opened");

        // Fill Customer Details
        await _page.Locator("#first-name")
                   .FillAsync("Vishnu");

        await _page.Locator("#last-name")
                   .FillAsync("Jadhav");

        await _page.Locator("#postal-code")
                   .FillAsync("412105");

        Console.WriteLine("Customer Details Entered");

        // Click Continue
        await _page.Locator("#continue")
                   .ClickAsync();

        Console.WriteLine("Navigated To Overview Page");

        // Verify Product On Overview Page
        string productName =
            await _page.Locator(".inventory_item_name")
                       .First
                       .TextContentAsync() ?? "";

        Console.WriteLine($"Product In Overview = {productName}");

        if (productName.Contains("Sauce Labs"))
        {
            Console.WriteLine("Product Found In Overview");
        }
        else
        {
            Console.WriteLine("Product Verification Failed");
        }

        // Click Finish
        await _page.Locator("#finish")
                   .ClickAsync();

        Console.WriteLine("Finish Clicked");

        // Wait For Complete Page
        await _page.WaitForURLAsync("**/checkout-complete.html");

        Console.WriteLine($"Current URL = {_page.Url}");

        // Get Confirmation Message
        string confirmation =
            await _page.Locator(".complete-header")
                       .TextContentAsync() ?? "";

        Console.WriteLine($"Confirmation Message = {confirmation}");

        if (confirmation.Contains("Thank you"))
        {
            Console.WriteLine("Order Successfully Placed");
        }
        else
        {
            Console.WriteLine("Order Confirmation Failed");
        }

        Console.WriteLine("Checkout Completed");
    }
}