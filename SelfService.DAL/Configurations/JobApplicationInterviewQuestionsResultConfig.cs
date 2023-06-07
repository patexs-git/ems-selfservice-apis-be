using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class JobApplicationInterviewQuestionsResultConfig : IEntityTypeConfiguration<JobApplicationInterviewQuestionsResult>
    {
        public void Configure(EntityTypeBuilder<JobApplicationInterviewQuestionsResult> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }
}
