using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Consts;
using SelfService.Entities.Entities;
using SelfService.Entities.Enum;

namespace SelfService.DAL.Configurations
{
    public class SavingDeductionConfig : IEntityTypeConfiguration<SavingDeduction>
    {
        public void Configure(EntityTypeBuilder<SavingDeduction> modelBuilder)
        {
            modelBuilder
                    .Property(c => c.RequestStatus)
                    .HasConversion(
                         v => v.ToString(),
                         v => (StatusParent)Enum.Parse(typeof(StatusParent), v))
                    .HasMaxLength(Constants.NameLength);


            modelBuilder
                   .Property(c => c.MasterRequestStatus)
                   .HasConversion(
                        v => v.ToString(),
                        v => (MasterRequestStatus)Enum.Parse(typeof(MasterRequestStatus), v))
                   .HasMaxLength(Constants.NameLength);



            modelBuilder
                    .HasMany(p => p.SavingDeductionActions)
                    .WithOne(c => c.SavingDeduction)
                    .HasForeignKey(c => c.SavingDeductionId);
        }
    }

}