using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class JobApplicationConfig : IEntityTypeConfiguration<JobApplication>
    {
        public void Configure(EntityTypeBuilder<JobApplication> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");

            //builder.HasOne(d => d.EmployeeProfile)
            //  .WithMany(p => p.JobApplications)
            //  .HasForeignKey(d => d.EmployeeId)
            //  .OnDelete(DeleteBehavior.ClientSetNull);
        }
    }
}
