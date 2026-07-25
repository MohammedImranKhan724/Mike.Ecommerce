namespace Admin.Web.Models;

public class PromoCodeModel
{
    public int Id { get; set; }
    public string Code { get; set; } = default!;
    public string Type { get; set; } = default!;
    public decimal Value { get; set; }
    public decimal MinOrderAmount { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public int MaxUses { get; set; }
    public int TimesUsed { get; set; }
    public bool IsActive { get; set; }
}

public record CreatePromoCodeRequest(string Code, string Type, decimal Value, decimal MinOrderAmount, DateTime ExpiresAtUtc, int MaxUses, bool IsActive);

public record UpdatePromoCodeRequest(string Code, string Type, decimal Value, decimal MinOrderAmount, DateTime ExpiresAtUtc, int MaxUses, bool IsActive);
