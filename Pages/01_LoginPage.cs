using Microsoft.Playwright;

namespace PlaywrightDemo.Pages;

public class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page)
    {
        _page = page;
    }

    public async Task Login()
    {
        await _page.GotoAsync("https://www.saucedemo.com/");

        await _page.Locator("#user-name")
                   .FillAsync("standard_user");

        await _page.Locator("#password")
                   .FillAsync("secret_sauce");

        await _page.Locator("#login-button")
                   .ClickAsync();

        Console.WriteLine("Login Successful");
    }
}
