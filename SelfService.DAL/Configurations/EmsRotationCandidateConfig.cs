using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class EmsRotationCandidateConfig : IEntityTypeConfiguration<EmsRotationCandidateDestination>
    {
        public void Configure(EntityTypeBuilder<EmsRotationCandidateDestination> builder)
        {

            builder.Property(e => e.Id).ValueGeneratedNever();
            //builder.HasOne(x => x.EMSRotationFlow).WithMany(x=>x.EmsRotationCandidateDestinations).HasForeignKey(x => x.EMSRotationFlowId);
        }
    }
}
