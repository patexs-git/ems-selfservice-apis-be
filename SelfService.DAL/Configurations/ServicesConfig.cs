using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class ServicesConfig : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            builder.HasIndex(e => e.FormCode);

            builder.Property(e => e.Id).ValueGeneratedOnAdd();

            builder.Property(e => e.BusinessServiceName).IsRequired();

            builder.Property(e => e.NameAr).IsRequired();
            builder.Property(e => e.NameEn).IsRequired();
            builder.Property(e => e.DisplayNameEn).IsRequired();
            builder.Property(e => e.DisplayNameAr).IsRequired();

            builder.HasOne(d => d.ParentService)
                .WithMany(p => p.SubServices)
                .HasForeignKey(d => d.ParentId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            builder.HasOne(d => d.Category)
                .WithMany(p => p.Services)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Services_Categories");
        }
    }
}
