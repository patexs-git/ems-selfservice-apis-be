using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class EntrancePermissionsRequestsConfig : IEntityTypeConfiguration<EntrancePermissionRequests>
    {
        public void Configure(EntityTypeBuilder<EntrancePermissionRequests> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }
    }

}