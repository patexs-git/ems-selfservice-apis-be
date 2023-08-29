using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.DAL.Configurations
{
    public class EmsRotationCandidateOriginalConfig : IEntityTypeConfiguration<EmsRotationCandidateOriginal>
    {
        public void Configure(EntityTypeBuilder<EmsRotationCandidateOriginal> builder)
        {

            builder.Property(e => e.Id).ValueGeneratedNever();
           // builder.HasOne(x => x.EMSRotationFlow).WithMany(x => x.EmsRotationCandidateOriginals).HasForeignKey(x => x.EMSRotationFlowId);
        }
    }
}
