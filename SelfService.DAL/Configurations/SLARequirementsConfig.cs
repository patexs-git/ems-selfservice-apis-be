using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.DAL.Configurations
{
    public class SLARequirementsConfig : IEntityTypeConfiguration<SLARequirementsConfigurations>
    {
        public void Configure(EntityTypeBuilder<SLARequirementsConfigurations> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");

        }
    }
}
