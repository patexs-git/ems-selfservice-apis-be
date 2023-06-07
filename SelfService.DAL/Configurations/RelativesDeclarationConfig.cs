using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.DAL.Configurations
{
   public class RelativesDeclarationConfig : IEntityTypeConfiguration<RelativesDeclaration>
    {
        public void Configure(EntityTypeBuilder<RelativesDeclaration> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
        }

    }
}
