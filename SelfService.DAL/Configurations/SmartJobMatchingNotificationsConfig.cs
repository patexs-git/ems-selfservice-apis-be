using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.DAL.Configurations
{
    public class SmartJobMatchingNotificationsConfig : IEntityTypeConfiguration<SmartJobMatchingNotificationsConfigurations>
    {
        public void Configure(EntityTypeBuilder<SmartJobMatchingNotificationsConfigurations> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");

        }
    }
}
