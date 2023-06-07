using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class RequestActivityTypeConfig : IEntityTypeConfiguration<RequestActivityType>
    {
        public void Configure(EntityTypeBuilder<RequestActivityType> builder)
        {
            builder.Property(e => e.Id).ValueGeneratedNever();

            builder.Property(e => e.NameAr)
                .IsRequired();

            builder.Property(e => e.NameEn)
                .IsRequired();
        }
    }
}
