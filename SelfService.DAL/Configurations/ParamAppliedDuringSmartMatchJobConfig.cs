using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class ParamAppliedDuringSmartMatchJobConfig : IEntityTypeConfiguration<ParamAppliedDuringSmartMatchJobConfigurations>
    {
        public void Configure(EntityTypeBuilder<ParamAppliedDuringSmartMatchJobConfigurations> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            
        }
    }
}
