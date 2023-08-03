using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.DAL.Configurations
{
    public class EMSTransferProcessRequestsDashboardConfig : IEntityTypeConfiguration<EMSTransferProcesRequestsDashboard>
    {
        public void Configure(EntityTypeBuilder<EMSTransferProcesRequestsDashboard> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }
}
