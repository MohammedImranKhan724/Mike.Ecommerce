using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;
using Shopping.Web.Models;
using Shopping.Web.Services;
using AuthorizeAttribute = Microsoft.AspNetCore.Authorization.AuthorizeAttribute;

namespace Shopping.Web.Pages.Checkout;

[Authorize]
public class IndexModel(IBasketApiService basketApiService) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public ShoppingCartModel Cart { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        Cart = await basketApiService.GetBasketAsync();

        if (Cart.Items.Count == 0)
        {
            return RedirectToPage("/Cart/Index");
        }

        Input.EmailAddress = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        Input.FirstName = User.FindFirstValue(ClaimTypes.GivenName) ?? string.Empty;
        Input.LastName = User.FindFirstValue(ClaimTypes.Surname) ?? string.Empty;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Cart = await basketApiService.GetBasketAsync();

        if (Cart.Items.Count == 0)
        {
            return RedirectToPage("/Cart/Index");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var customerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var request = new BasketCheckoutRequest(
            CustomerId: customerId,
            FirstName: Input.FirstName,
            LastName: Input.LastName,
            EmailAddress: Input.EmailAddress,
            AddressLine: Input.AddressLine,
            Country: Input.Country,
            State: Input.State,
            ZipCode: Input.ZipCode,
            CardName: Input.CardName,
            CardNumber: Input.CardNumber,
            Expiration: Input.Expiration,
            Cvv: Input.Cvv,
            PaymentMethod: Input.PaymentMethod,
            PromoCode: string.IsNullOrWhiteSpace(Input.PromoCode) ? null : Input.PromoCode.Trim());

        try
        {
            await basketApiService.CheckoutAsync(request);
        }
        catch (ApiException ex)
        {
            ErrorMessage = await ex.GetUserMessageAsync();
            return Page();
        }

        // Checkout is accepted asynchronously (basket is cleared immediately, but payment and
        // inventory reservation happen later via the order fulfillment saga) — the order's real
        // outcome shows up on the Orders page once the saga completes.
        TempData["StatusMessage"] = "Your order has been placed! Track its status below.";
        return RedirectToPage("/Orders/Index");
    }

    public class InputModel
    {
        [Required, Display(Name = "First name")]
        public string FirstName { get; set; } = default!;

        [Required, Display(Name = "Last name")]
        public string LastName { get; set; } = default!;

        [Required, EmailAddress, Display(Name = "Email address")]
        public string EmailAddress { get; set; } = default!;

        [Required, Display(Name = "Address")]
        public string AddressLine { get; set; } = default!;

        [Required]
        public string Country { get; set; } = default!;

        [Required]
        public string State { get; set; } = default!;

        [Required, Display(Name = "ZIP code")]
        public string ZipCode { get; set; } = default!;

        [Required, Display(Name = "Name on card")]
        public string CardName { get; set; } = default!;

        [Required, Display(Name = "Card number"), CreditCard]
        public string CardNumber { get; set; } = default!;

        [Required, Display(Name = "Expiration (MM/YY)")]
        public string Expiration { get; set; } = default!;

        [Required, StringLength(4, MinimumLength = 3)]
        public string Cvv { get; set; } = default!;

        [Display(Name = "Payment method")]
        public int PaymentMethod { get; set; } = 1;

        [Display(Name = "Promo code")]
        public string? PromoCode { get; set; }
    }
}
