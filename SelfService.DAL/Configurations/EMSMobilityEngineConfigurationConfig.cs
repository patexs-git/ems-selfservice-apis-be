using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.DAL.Configurations
{
    public class EMSMobilityEngineConfigurationConfig : IEntityTypeConfiguration<EMSMobilityEngineConfiguration>
    {
        public void Configure(EntityTypeBuilder<EMSMobilityEngineConfiguration> builder)
        {
            builder.ToTable("EMSMobilityEngineConfigurations");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }
}
