using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.DAL.Configurations
{
    public class EMSRotationFlowConfig : IEntityTypeConfiguration<EMSRotationFlow>
    {
        public void Configure(EntityTypeBuilder<EMSRotationFlow> builder)
        {

            builder.Property(e => e.Id).ValueGeneratedNever();
        }
    }
}
