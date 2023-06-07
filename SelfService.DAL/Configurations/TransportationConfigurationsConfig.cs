using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
   public class TransportationConfigurationsConfig : IEntityTypeConfiguration<TransportationConfigurations>
    {
        public void Configure(EntityTypeBuilder<TransportationConfigurations> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }
}
