using Discount.Grpc.Models;
using Microsoft.EntityFrameworkCore;

namespace Discount.Grpc.Data;

public class DiscountContext(DbContextOptions<DiscountContext> options) : DbContext(options)
{
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<PromoCode> PromoCodes => Set<PromoCode>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Coupon>().ToTable("coupon").HasData(
            new Coupon
            {
                Id = 1,
                ProductId = Guid.Parse("5334c996-8457-4cf0-815c-ed2b77c4ff61"),
                ProductName = "IPhone X",
                Description = "IPhone Discount",
                Amount = 5000
            },
            new Coupon
            {
                Id = 2,
                ProductId = Guid.Parse("c67d6323-e8b1-4bdf-9a75-b0d0d2e7e914"),
                ProductName = "Samsung 10",
                Description = "Samsung Discount",
                Amount = 3000
            });

        modelBuilder.Entity<PromoCode>().ToTable("promo_code")
            .HasIndex(p => p.Code).IsUnique();

        modelBuilder.Entity<PromoCode>().HasData(
            new PromoCode
            {
                Id = 1,
                Code = "SAVE10",
                Type = PromoCodeType.Percent,
                Value = 10,
                MinOrderAmount = 10000m,
                ExpiresAtUtc = new DateTime(2027, 12, 31, 0, 0, 0, DateTimeKind.Utc),
                MaxUses = 1000,
                TimesUsed = 0,
                IsActive = true
            },
            new PromoCode
            {
                Id = 2,
                Code = "FLAT500",
                Type = PromoCodeType.Flat,
                Value = 500m,
                MinOrderAmount = 5000m,
                ExpiresAtUtc = new DateTime(2027, 12, 31, 0, 0, 0, DateTimeKind.Utc),
                MaxUses = 1000,
                TimesUsed = 0,
                IsActive = true
            });
    }
}
