using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
   public class K9ConfigurationsConfig : IEntityTypeConfiguration<K9Configurations>
    {
        public void Configure(EntityTypeBuilder<K9Configurations> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }
}
