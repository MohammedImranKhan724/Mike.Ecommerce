namespace Admin.Web.Models;

public class ProductStockModel
{
    public Guid ProductId { get; set; }
    public int QuantityOnHand { get; set; }
    public int QuantityReserved { get; set; }
    public int QuantityAvailable => QuantityOnHand - QuantityReserved;
}

public record AdjustStockRequest(int QuantityDelta);
