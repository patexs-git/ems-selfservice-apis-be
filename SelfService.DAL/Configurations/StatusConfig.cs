using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class StatusConfig : IEntityTypeConfiguration<RequestStatus>
    {
        public void Configure(EntityTypeBuilder<RequestStatus> builder)
        {
            builder.Property(e => e.NameAr)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.NameEn).HasMaxLength(50);
            builder.HasOne(d => d.Parent)
                .WithMany(p => p.ChildStatuses)
                .HasForeignKey(d => d.ParentId)
                .OnDelete(DeleteBehavior.ClientSetNull);

        }
    }
}
