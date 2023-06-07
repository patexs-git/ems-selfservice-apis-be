using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class SurveysFormsConfig : IEntityTypeConfiguration<SurveysForms>
    {
        public void Configure(EntityTypeBuilder<SurveysForms> builder)
        {
            builder.Property(e => e.Id).IsRequired().ValueGeneratedNever();
        }
    }
}
