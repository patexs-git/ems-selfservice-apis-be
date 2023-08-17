using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class EMSServiceGroupConfig : IEntityTypeConfiguration<EMSServiceGroup>
    {
        public void Configure(EntityTypeBuilder<EMSServiceGroup> builder)
        {
            builder.Property(e => e.Id).ValueGeneratedNever();
        }
    }
}