using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;
using System.Reflection.Emit;

namespace SelfService.DAL.Configurations
{
    public class EMSServiceConfig : IEntityTypeConfiguration<EMSService>
    {
        public void Configure(EntityTypeBuilder<EMSService> builder)
        {
            builder.Property(e => e.Id).ValueGeneratedNever();
            builder.Property(e => e.NameEn).HasMaxLength(255).IsRequired();
            builder.Property(e => e.NameAr).HasMaxLength(255).IsRequired();
        }
    }
}