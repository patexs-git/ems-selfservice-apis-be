using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class SmartMatchNotificationHistoryConfig : IEntityTypeConfiguration<SmartMatchNotificationHistory>
    {
        public void Configure(EntityTypeBuilder<SmartMatchNotificationHistory> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");

            builder.HasOne(d => d.Employee)
               .WithMany(p => p.SmartMatchNotificationHistory)
               .HasForeignKey(d => d.EmployeeId)
               .OnDelete(DeleteBehavior.ClientSetNull);

            builder.HasOne(d => d.JobVacancy)
           .WithMany(p => p.SmartMatchNotificationHistory)
           .HasForeignKey(d => d.JobVacancyId)
           .OnDelete(DeleteBehavior.ClientSetNull);
        }
    }
}
