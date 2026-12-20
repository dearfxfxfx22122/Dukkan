using Domain.Models.OrderModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.DukkanSol.Configuration
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(o => o.OrderStatus)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(o => o.TotalAmount)
                .HasPrecision(18, 3);

            builder.HasOne(o => o.Payment)
                .WithOne(p => p.Order)
                .HasForeignKey < Domain.Models.PaymentModel.Payment>(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class OrderItemsConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.Property(i => i.UnitPrice)
                .HasPrecision(18, 3);

            builder.HasOne(i => i.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
