using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class EMSRotationRequestConfig : IEntityTypeConfiguration<EMSRotationRequest>
    {
        public void Configure(EntityTypeBuilder<EMSRotationRequest> builder)
        {
            builder.Property(e => e.Id).ValueGeneratedNever();
            builder.Property(e => e.RequestType).HasMaxLength(255);
            builder.Property(e => e.SectorId).HasMaxLength(255);
            builder.Property(e => e.SectorEn).HasMaxLength(255);
            builder.Property(e => e.SectorAr).HasMaxLength(255);
            builder.Property(e => e.RotationPeriodType).HasMaxLength(255);
            builder.Property(e => e.RequestOrder).HasMaxLength(255);
            builder.Property(e => e.CreatedByEmpId).HasMaxLength(255);
            builder.Property(e => e.CreatedByEmpEmail).HasMaxLength(255);
        }
    }
}
