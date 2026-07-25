using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.Domain.Enums;
using Ordering.Domain.Models;
using Ordering.Domain.ValueObjects;

namespace Ordering.Infrastructure.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id)
            .HasConversion(id => id.Value, value => OrderId.Of(value))
            .ValueGeneratedNever();

        builder.Property(o => o.CustomerId)
            .HasConversion(id => id.Value, value => CustomerId.Of(value));

        builder.ComplexProperty(o => o.OrderName, name =>
        {
            name.Property(n => n.Value).HasColumnName("OrderName").HasMaxLength(100).IsRequired();
        });

        builder.ComplexProperty(o => o.ShippingAddress, address =>
        {
            address.Property(a => a.FirstName).HasColumnName("ShippingFirstName").HasMaxLength(100);
            address.Property(a => a.LastName).HasColumnName("ShippingLastName").HasMaxLength(100);
            address.Property(a => a.EmailAddress).HasColumnName("ShippingEmailAddress").HasMaxLength(256);
            address.Property(a => a.AddressLine).HasColumnName("ShippingAddressLine").HasMaxLength(250);
            address.Property(a => a.Country).HasColumnName("ShippingCountry").HasMaxLength(100);
            address.Property(a => a.State).HasColumnName("ShippingState").HasMaxLength(100);
            address.Property(a => a.ZipCode).HasColumnName("ShippingZipCode").HasMaxLength(20);
        });

        builder.ComplexProperty(o => o.BillingAddress, address =>
        {
            address.Property(a => a.FirstName).HasColumnName("BillingFirstName").HasMaxLength(100);
            address.Property(a => a.LastName).HasColumnName("BillingLastName").HasMaxLength(100);
            address.Property(a => a.EmailAddress).HasColumnName("BillingEmailAddress").HasMaxLength(256);
            address.Property(a => a.AddressLine).HasColumnName("BillingAddressLine").HasMaxLength(250);
            address.Property(a => a.Country).HasColumnName("BillingCountry").HasMaxLength(100);
            address.Property(a => a.State).HasColumnName("BillingState").HasMaxLength(100);
            address.Property(a => a.ZipCode).HasColumnName("BillingZipCode").HasMaxLength(20);
        });

        builder.ComplexProperty(o => o.Payment, payment =>
        {
            payment.Property(p => p.CardName).HasColumnName("PaymentCardName").HasMaxLength(100);
            payment.Property(p => p.CardNumber).HasColumnName("PaymentCardNumber").HasMaxLength(24);
            payment.Property(p => p.Expiration).HasColumnName("PaymentExpiration").HasMaxLength(10);
            payment.Property(p => p.Cvv).HasColumnName("PaymentCvv").HasMaxLength(4);
            payment.Property(p => p.PaymentMethod).HasColumnName("PaymentMethod");
        });

        // Deliberately no DB-level default here — the reference project had a domain/DB default
        // mismatch (domain defaulted to Pending, DB defaulted to Draft); Order.Create() always
        // sets Status explicitly, so a DB default would just be redundant, unreachable code.
        builder.Property(o => o.Status)
            .HasConversion(status => status.ToString(), value => Enum.Parse<OrderStatus>(value))
            .HasMaxLength(20);

        builder.Property(o => o.PromoCode).HasMaxLength(30);
        builder.Property(o => o.DiscountAmount);

        builder.Property(o => o.CreatedBy).HasMaxLength(100);
        builder.Property(o => o.LastModifiedBy).HasMaxLength(100);

        builder.HasMany(o => o.OrderItems)
            .WithOne()
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(o => o.OrderItems).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
