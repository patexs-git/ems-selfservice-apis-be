using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
   public class HousingConfigurationsConfig : IEntityTypeConfiguration<HousingConfigurations>
    {
        public void Configure(EntityTypeBuilder<HousingConfigurations> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }

    }
}
