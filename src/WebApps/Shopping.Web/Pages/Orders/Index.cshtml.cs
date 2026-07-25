using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shopping.Web.Models;
using Shopping.Web.Services;

namespace Shopping.Web.Pages.Orders;

[Authorize]
public class IndexModel(IOrderingApiService orderingApiService) : PageModel
{
    public List<OrderModel> Orders { get; set; } = [];

    public async Task OnGetAsync()
    {
        var customerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        Orders = (await orderingApiService.GetOrdersByCustomerAsync(customerId))
            .OrderByDescending(o => o.Id)
            .ToList();
    }

    public static string StatusBadgeClass(string status) => status switch
    {
        "Pending" => "text-bg-warning",
        "Paid" => "text-bg-info",
        "Shipped" => "text-bg-primary",
        "Completed" => "text-bg-success",
        "Cancelled" => "text-bg-danger",
        _ => "text-bg-secondary"
    };

    public static readonly string[] FulfillmentSteps = ["Pending", "Paid", "Shipped", "Completed"];

    // Index into FulfillmentSteps of the furthest step reached, or -1 for Cancelled/unknown.
    public static int StepIndex(string status) => Array.IndexOf(FulfillmentSteps, status);
}
