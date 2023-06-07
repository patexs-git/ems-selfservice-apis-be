using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class AdminDashboardConfig : IEntityTypeConfiguration<AdminDashboardRequestList>
    {
        public void Configure(EntityTypeBuilder<AdminDashboardRequestList> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");

            builder.HasOne(a => a.Request)
            .WithOne(b => b.AdminDashboardRequestList)
            .HasForeignKey<AdminDashboardRequestList>(b => b.RequestId);

            builder.HasOne(d => d.RequestPendingOn)
                   .WithMany(p => p.AdminDashboardRequestList)
                   .HasForeignKey(d => d.RequestPendingOnId);

            builder.HasOne(d => d.Status)
                  .WithMany(p => p.AdminDashboardRequestList)
                  .HasForeignKey(d => d.StatusId);
        }
    }
}
