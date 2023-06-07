using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class SurveysConfig : IEntityTypeConfiguration<Surveys>
    {
        public void Configure(EntityTypeBuilder<Surveys> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");

            builder.HasOne(d => d.Status)
                .WithMany(p => p.Surveys)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("FK_Survey_SurveyStatus");
            builder.HasOne(d => d.SurveyForm)
                .WithMany(p => p.Surveys)
                .HasForeignKey(d => d.SurveyFormId)
                .HasConstraintName("FK_Survey_SurveyForms");
            builder.HasOne(d => d.Request)
                .WithMany(p => p.Surveys)
                .HasForeignKey(d => d.RequestId)
                .HasConstraintName("FK_Survey_Requests");
            builder.Property(x => x.SurveyNumber)
                .IsRequired()
                .HasDefaultValueSql("NEXT VALUE FOR SurveyNumber");
        }
    }
}
