using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
   public class RelocationConfigurationsConfig : IEntityTypeConfiguration<RelocationConfigurations>
    {
        public void Configure(EntityTypeBuilder<RelocationConfigurations> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }
}
