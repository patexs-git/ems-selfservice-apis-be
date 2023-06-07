using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.DAL.Configurations
{
    public class HandoverChecklistConfig : IEntityTypeConfiguration<HandoverChecklistConfiguration>
    {
        public void Configure(EntityTypeBuilder<HandoverChecklistConfiguration> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }
}
