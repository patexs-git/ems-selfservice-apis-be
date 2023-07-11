using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Consts;
using SelfService.Entities.Entities;
using SelfService.Entities.Enum;

namespace SelfService.DAL.Configurations
{
    public class SavingDeductionActionConfig : IEntityTypeConfiguration<SavingDeductionAction>
    {
        public void Configure(EntityTypeBuilder<SavingDeductionAction> modelBuilder)
        {

            modelBuilder
                    .Property(c => c.RequestStatus)
                    .HasDefaultValue(SavingDeductionActionStatus.Pending)
                       .HasConversion(
                         v => v.ToString(),
                         v => (SavingDeductionActionStatus)Enum.Parse(typeof(SavingDeductionActionStatus), v))
                   .HasMaxLength(Constants.NameLength);

            modelBuilder
                    .Property(c => c.RequestType)
                       .HasConversion(
                         v => v.ToString(),
                         v => (SavingDeductionRequestType)Enum.Parse(typeof(SavingDeductionRequestType), v))
                   .HasMaxLength(Constants.NameLength);
        }
    }

}