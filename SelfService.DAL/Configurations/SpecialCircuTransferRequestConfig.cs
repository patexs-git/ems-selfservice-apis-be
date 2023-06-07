using SelfService.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace SelfService.DAL.Configurations
{
   public class SpecialCircuTransferRequestConfig : IEntityTypeConfiguration<SpecialCircuTransferRequest>
    {
        public void Configure(EntityTypeBuilder<SpecialCircuTransferRequest> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }
}
