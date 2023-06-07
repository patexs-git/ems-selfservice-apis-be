using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class ServiceVisibilityConfig : IEntityTypeConfiguration<ServiceVisibilityManagement>
    {
        public void Configure(EntityTypeBuilder<ServiceVisibilityManagement> builder)
        {
            builder.Property(e => e.VisibilityValue);
            //builder
            //    .HasIndex(p => new { p.ServiceId, p.VisibilityCode, p.VisibilityValue }).HasName("VisibilityIndex").IsUnique();

            builder.HasOne(p => p.VisibilityManagement)
                .WithMany(p => p.ServiceVisibilityManagements)
                .HasForeignKey(p => p.VisibilityCode).IsRequired();

        }
    }
}
