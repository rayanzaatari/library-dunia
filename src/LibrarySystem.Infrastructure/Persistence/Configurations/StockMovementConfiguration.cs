using LibrarySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibrarySystem.Infrastructure.Persistence.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.Property(s => s.Reason).HasMaxLength(200).IsRequired();
        builder.HasOne<Book>().WithMany().HasForeignKey(s => s.BookId)
        .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(s => s.BookId);
    }
}