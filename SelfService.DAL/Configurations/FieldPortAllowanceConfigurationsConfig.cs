using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class FieldPortAllowanceConfigurationsConfig : IEntityTypeConfiguration<FieldPortAllowanceConfigurations>
    {
        public void Configure(EntityTypeBuilder<FieldPortAllowanceConfigurations> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }
}
