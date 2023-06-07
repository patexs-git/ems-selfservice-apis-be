using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class CategoriesConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasIndex(e => e.ParentId);

            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();
            builder.Property(e => e.NameEn)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(e => e.NameAr)
                .HasMaxLength(255);

            builder.HasOne(d => d.Parent)
                .WithMany(p => p.SubCategories)
                .HasForeignKey(d => d.ParentId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        }
    }
}
