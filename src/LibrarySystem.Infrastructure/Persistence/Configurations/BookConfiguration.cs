using LibrarySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibrarySystem.Infrastructure.Persistence.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books", tableBuilder =>
        {
            tableBuilder.HasCheckConstraint(
                "CK_Books_AvailableCopies_NonNegative",
                "[AvailableCopies] >= 0");
            tableBuilder.HasCheckConstraint(
                "CK_Books_TotalCopies_NonNegative",
                "[TotalCopies] >= 0");
            tableBuilder.HasCheckConstraint(
                "CK_Books_AvailableCopies_Lte_TotalCopies",
                "[AvailableCopies] <= [TotalCopies]");
        });

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Isbn)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(b => b.Isbn)
            .IsUnique();

        builder.HasOne<Author>()
            .WithMany()
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(b => b.RowVersion)
            .IsRowVersion();
    }
}