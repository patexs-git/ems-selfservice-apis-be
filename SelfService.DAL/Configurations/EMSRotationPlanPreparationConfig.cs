using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class EMSRotationPlanPreparationConfig : IEntityTypeConfiguration<EMSRotationPlanPreparation>
    {
        public void Configure(EntityTypeBuilder<EMSRotationPlanPreparation> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            builder.Property(e => e.RotationType).IsRequired().HasMaxLength(255);
            builder.Property(e => e.EMSRotationPlanPreparationDetails).IsRequired();
            builder.Property(e => e.CreatedById).HasMaxLength(255);

        }
    }
}
