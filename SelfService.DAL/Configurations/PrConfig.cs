using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class PrConfig : IEntityTypeConfiguration<PrDetail>
    {
        public void Configure(EntityTypeBuilder<PrDetail> builder)
        {
            builder.HasOne(d => d.Rfp)
               .WithMany(p => p.PrList)
               .HasForeignKey(d => d.RfpId)
               .HasConstraintName("FK_Rfp_Pr");
        }
    }
}
