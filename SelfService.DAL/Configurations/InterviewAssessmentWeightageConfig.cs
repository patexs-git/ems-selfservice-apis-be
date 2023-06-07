using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class InterviewAssessmentWeightageConfig : IEntityTypeConfiguration<InterviewAssessmentWeightageConfigurations>
    {
        public void Configure(EntityTypeBuilder<InterviewAssessmentWeightageConfigurations> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }

    }
}
