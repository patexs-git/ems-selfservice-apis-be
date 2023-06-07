using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class PoConfig : IEntityTypeConfiguration<PoDetail>
    {
        public void Configure(EntityTypeBuilder<PoDetail> builder)
        {
            builder.HasOne(d => d.Rfp)
            .WithMany(p => p.PoList)
            .HasForeignKey(d => d.RfpId)
            .HasConstraintName("FK_Rfp_Po");
        }
    }
}
