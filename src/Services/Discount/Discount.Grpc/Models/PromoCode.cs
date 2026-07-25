namespace Discount.Grpc.Models;

public enum PromoCodeType
{
    Percent,
    Flat
}

public class PromoCode
{
    public int Id { get; set; }
    public string Code { get; set; } = default!;
    public PromoCodeType Type { get; set; }
    public decimal Value { get; set; }
    public decimal MinOrderAmount { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public int MaxUses { get; set; }
    public int TimesUsed { get; set; }
    public bool IsActive { get; set; } = true;
}
