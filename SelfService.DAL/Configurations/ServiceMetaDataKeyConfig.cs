using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;


namespace SelfService.DAL.Configurations
{
    public class ServiceMetaDataKeyConfig : IEntityTypeConfiguration<ServiceMetaDataKeys>
    {
        public void Configure(EntityTypeBuilder<ServiceMetaDataKeys> builder)
        {

            builder.Property(e => e.Id).ValueGeneratedOnAdd();
            //builder.HasIndex(e => e.Key).IsUnique();
            //builder.HasIndex(e => e.KeyCode).IsUnique();

        }
    }
}
