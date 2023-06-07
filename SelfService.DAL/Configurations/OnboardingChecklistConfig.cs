using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.DAL.Configurations
{
    public class OnboardingChecklistConfig : IEntityTypeConfiguration<OnboardingChecklistConfiguration>
    {
        public void Configure(EntityTypeBuilder<OnboardingChecklistConfiguration> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }
}
