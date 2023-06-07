using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class SurveryStatusConfig : IEntityTypeConfiguration<SurveysStatus>
    {
        public void Configure(EntityTypeBuilder<SurveysStatus> builder)
        {
            builder.Property(x => x.Id)
                .IsRequired(true)
                .HasDefaultValueSql("NEXT VALUE FOR StatusId");
        }
    }
}
