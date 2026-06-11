using Microsoft.Playwright;

namespace PlaywrightDemo.Pages;

public class CartPage
{
    private readonly IPage _page;

    public CartPage(IPage page)
    {
        _page = page;
    }

    public async Task ValidateCart()
    {
        // Add Product 1
        await _page.Locator("#add-to-cart-sauce-labs-backpack")
                   .ClickAsync();

        // Add Product 2
        await _page.Locator("#add-to-cart-sauce-labs-bike-light")
                   .ClickAsync();

        Console.WriteLine("Added 2 Products");

        // Verify Cart Count = 2
        string cartCount = await _page.Locator(".shopping_cart_badge")
                                      .TextContentAsync();

        Console.WriteLine($"Cart Count = {cartCount}");

        if (cartCount == "2")
            Console.WriteLine("Cart Count Verified : 2");
        else
            Console.WriteLine("Cart Count Validation Failed");

        // Remove Backpack
        await _page.Locator("#remove-sauce-labs-backpack")
                   .ClickAsync();

        Console.WriteLine("Removed Backpack");

        // Verify Cart Count = 1
        string updatedCount = await _page.Locator(".shopping_cart_badge")
                                         .TextContentAsync();

        Console.WriteLine($"Cart Count After Remove = {updatedCount}");

        if (updatedCount == "1")
            Console.WriteLine("Cart Count Verified : 1");
        else
            Console.WriteLine("Cart Count Validation Failed");

        // Open Cart
        await _page.Locator(".shopping_cart_link")
                   .ClickAsync();

        Console.WriteLine("Cart Opened");

        // Verify Remaining Product
        string productName = await _page.Locator(".inventory_item_name")
                                        .TextContentAsync();

        Console.WriteLine($"Product In Cart = {productName}");

        if (productName == "Sauce Labs Bike Light")
            Console.WriteLine("Correct Product Present");
        else
            Console.WriteLine("Incorrect Product Present");
    }
}