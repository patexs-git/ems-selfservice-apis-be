using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class TieBreakCriteriaConfig : IEntityTypeConfiguration<TieBreakCriteriaConfigurations>
    {
        public void Configure(EntityTypeBuilder<TieBreakCriteriaConfigurations> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            //builder.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
            //builder.Property(e => e.ModifiedDate).HasDefaultValueSql("GETDATE()");
            //builder.Property(e => e.IsDeleted).HasDefaultValueSql("0");
        }
    }
}
