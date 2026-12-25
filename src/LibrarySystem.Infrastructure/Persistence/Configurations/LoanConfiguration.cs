using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibrarySystem.Infrastructure.Persistence.Configurations;

public class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.ToTable("Loans");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.BorrowerId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(l => l.BorrowedAtUtc).IsRequired();
        builder.Property(l => l.DueAtUtc).IsRequired();

        builder.HasOne<Book>()
            .WithMany()
            .HasForeignKey(l => l.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
           .WithMany()
           .HasForeignKey(l => l.BorrowerId)
           .OnDelete(DeleteBehavior.Restrict);
    }
}