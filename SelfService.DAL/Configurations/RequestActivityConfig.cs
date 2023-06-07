using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class RequestActivityConfig : IEntityTypeConfiguration<RequestActivity>
    {
        public void Configure(EntityTypeBuilder<RequestActivity> builder)
        {

            builder.Property(e => e.ActivityTextAr)
                .IsRequired();
            builder.Property(e => e.ActivityTextEn)
                .IsRequired();

            builder.HasOne(d => d.RequestActivityType)
                .WithMany(p => p.RequestActivity)
                .HasForeignKey(d => d.RequestActivityTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RequestActivity_RequestActivityType");

            builder.HasOne(d => d.Request)
                .WithMany(p => p.Activities)
                .HasForeignKey(d => d.RequestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RequestActivity_Request");
        }
    }
}
