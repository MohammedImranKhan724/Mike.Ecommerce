using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.Application.Sagas.OrderFulfillment;

namespace Ordering.Infrastructure.Data.Configurations;

public class OrderFulfillmentSagaStateConfiguration : IEntityTypeConfiguration<OrderFulfillmentSagaState>
{
    public void Configure(EntityTypeBuilder<OrderFulfillmentSagaState> builder)
    {
        builder.ToTable("order_fulfillment_saga_state");

        builder.HasKey(s => s.CorrelationId);
        builder.Property(s => s.CurrentState).HasMaxLength(64);
        builder.Property(s => s.CustomerEmail).HasMaxLength(256);
        builder.Property(s => s.CustomerName).HasMaxLength(200);
        builder.Property(s => s.LinesJson).HasColumnType("nvarchar(max)");
        builder.Property(s => s.FailureReason).HasMaxLength(500);
        builder.Property(s => s.RowVersion).IsRowVersion();
    }
}
