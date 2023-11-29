using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.DAL.Configurations
{
   public class JobVaccancyConfig : IEntityTypeConfiguration<JobVacancy>
    {
        public void Configure(EntityTypeBuilder<JobVacancy> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            builder.HasOne(a => a.Request)
           .WithOne(b => b.JobVacancy).HasForeignKey<JobVacancy>(b => b.RequestId);
            builder.HasOne(d => d.ScoringEngineConfigurations)
             .WithMany(p => p.JobVacancy)
             .HasForeignKey(d => d.ScoringEngineConfigurationsId);
            builder.HasOne(d => d.TieBreakCriteriaConfigurations)
                .WithMany(p => p.JobVacancy)
                .HasForeignKey(d => d.TieBreakCriteriaConfigurationsId);
            builder.HasOne(d => d.InterviewAssessmentWeightageConfigurations)
             .WithMany(p => p.JobVacancy)
             .HasForeignKey(d => d.InterviewAssessmentWeightageConfigurationsId);
            builder.HasOne(d => d.GeneralSettingsConfigurations)
            .WithMany(p => p.JobVacancy)
            .HasForeignKey(d => d.GeneralSettingsConfigurationsId);
            builder.HasOne(d => d.InterviewEvaluationTemplateConfigurations)
        .WithMany(p => p.JobVacancy)
        .HasForeignKey(d => d.InterviewEvaluationTemplateConfigurationsId);
            builder.HasOne(d => d.ParamAppliedDuringSmartMatchJobConfigurations)
       .WithMany(p => p.JobVacancy)
       .HasForeignKey(d => d.ParamAppliedDuringSmartMatchJobConfigurationsId);
            builder.HasOne(d => d.SmartJobMatchingNotificationsConfigurations)
    .WithMany(p => p.JobVacancy)
    .HasForeignKey(d => d.SmartJobMatchingNotificationsConfigurationsId);
            builder.HasOne(d => d.SLARequirementsConfigurations)
 .WithMany(p => p.JobVacancy)
 .HasForeignKey(d => d.SLARequirementsConfigurationsId);
            builder.HasIndex(u => u.Code).IsUnique();
            builder.Property(es => es.EffectiveStatus).HasMaxLength(3);
        }
    }
}