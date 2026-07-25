namespace BuildingBlocks.Auth.Constants;

/// <summary>Well-known permission-claim values, also used as authorization policy names.</summary>
public static class Permissions
{
    public const string CatalogRead = "catalog.read";
    public const string CatalogWrite = "catalog.write";
    public const string CatalogCategoryManage = "catalog.category-manage";

    public const string BasketManage = "basket.manage";

    public const string OrdersRead = "orders.read";
    public const string OrdersWrite = "orders.write";

    public const string InventoryRead = "inventory.read";
    public const string InventoryWrite = "inventory.write";

    public const string PaymentProcess = "payment.process";

    public const string DiscountManage = "discount.manage";
}
