using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.DAL.Configurations
{
    public class ITReceiveRequestConfig : IEntityTypeConfiguration<ITReceiveRequestConfiguration>
    {
        public void Configure(EntityTypeBuilder<ITReceiveRequestConfiguration> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }
}
