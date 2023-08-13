using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class EMSRotationPlanPreparationConfig : IEntityTypeConfiguration<EMSRotationPlanPreparation>
    {
        public void Configure(EntityTypeBuilder<EMSRotationPlanPreparation> builder)
        {
            builder.ToTable("EMSRotationPlanPreparation");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }
}
