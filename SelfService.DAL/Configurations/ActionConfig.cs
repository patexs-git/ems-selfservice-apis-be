using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class ActionConfig : IEntityTypeConfiguration<Action>
    {
        public void Configure(EntityTypeBuilder<Action> builder)
        {

            builder.Property(e => e.Id).ValueGeneratedNever();

            builder.Property(e => e.ActionTakenLabelEn).HasMaxLength(255);
            builder.Property(e => e.ActionTakenLabelAr).HasMaxLength(255);

            builder.Property(e => e.LabelAr).IsRequired().HasMaxLength(255);

            builder.Property(e => e.LabelEn).IsRequired().HasMaxLength(255);

            builder.Property(e => e.Name).IsRequired().HasMaxLength(255);
            builder.Property(e => e.ButtonStyleCode).HasMaxLength(50);


        }
    }
}
