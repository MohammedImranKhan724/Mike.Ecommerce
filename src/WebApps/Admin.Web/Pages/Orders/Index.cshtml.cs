using Admin.Web.Models;
using Admin.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;

namespace Admin.Web.Pages.Orders;

public class IndexModel(IOrderingApiService orderingApiService) : PageModel
{
    private const int PageSize = 20;

    public List<OrderModel> Orders { get; set; } = [];
    public int PageIndex { get; set; }
    public int TotalPages { get; set; }

    public async Task OnGetAsync(int pageIndex = 0)
    {
        var result = await orderingApiService.GetOrdersAsync(pageIndex, PageSize);
        Orders = result.Data;
        PageIndex = result.PageIndex;
        TotalPages = Math.Max(1, (int)Math.Ceiling(result.Count / (double)PageSize));
    }

    public async Task<IActionResult> OnPostUpdateStatusAsync(Guid id, string status)
    {
        try
        {
            await orderingApiService.UpdateOrderStatusAsync(id, new UpdateOrderStatusRequest(status));
            return new JsonResult(new { success = true, status });
        }
        catch (ApiException ex)
        {
            return new JsonResult(new { success = false, message = await ex.GetUserMessageAsync() }) { StatusCode = 400 };
        }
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

    // Only the legal next transition(s) for the order's current status — matches Order's own
    // domain guards (Pending->Paid->Shipped->Completed, cancellable any time before Completed).
    public static (string Status, string Label)[] NextActions(string status) => status switch
    {
        "Pending" => [("Paid", "Confirm payment"), ("Cancelled", "Cancel")],
        "Paid" => [("Shipped", "Mark shipped"), ("Cancelled", "Cancel")],
        "Shipped" => [("Completed", "Mark completed"), ("Cancelled", "Cancel")],
        _ => []
    };
}
