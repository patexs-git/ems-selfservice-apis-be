using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
   public class DistantLocationConfigurationsConfig : IEntityTypeConfiguration<DistantLocationConfigurations>
    {
        public void Configure(EntityTypeBuilder<DistantLocationConfigurations> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }
}
