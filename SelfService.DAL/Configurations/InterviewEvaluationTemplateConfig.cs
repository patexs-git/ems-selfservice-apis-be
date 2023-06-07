using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class InterviewEvaluationTemplateConfig : IEntityTypeConfiguration<InterviewEvaluationTemplateConfigurations>
    {
        public void Configure(EntityTypeBuilder<InterviewEvaluationTemplateConfigurations> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");

        }
    }
}
