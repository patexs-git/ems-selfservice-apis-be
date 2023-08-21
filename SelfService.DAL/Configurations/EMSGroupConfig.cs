using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class EMSGroupConfig : IEntityTypeConfiguration<EMSGroup>
    {
        public void Configure(EntityTypeBuilder<EMSGroup> builder)
        {
            builder.Property(e => e.Id).ValueGeneratedNever();
            builder.Property(e => e.Code).HasMaxLength(255).IsRequired();
            builder.Property(e => e.NameEn).HasMaxLength(255).IsRequired();
            builder.Property(e => e.NameAr).HasMaxLength(255).IsRequired();
        }
    }
}