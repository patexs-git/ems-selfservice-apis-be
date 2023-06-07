using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class ScoringEngineConfig : IEntityTypeConfiguration<ScoringEngineConfigurations>
    {
        public void Configure(EntityTypeBuilder<ScoringEngineConfigurations> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }
}
