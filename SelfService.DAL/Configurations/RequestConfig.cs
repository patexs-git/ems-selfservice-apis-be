using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{


    public class RequestConfig : IEntityTypeConfiguration<Request>
    {
        public void Configure(EntityTypeBuilder<Request> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");

            builder.HasIndex(e => e.ServiceId);

            builder.HasIndex(e => e.StatusId);

            builder.HasIndex(e => e.UserId);

            builder.HasIndex(x => x.RequestOrder).IsUnique();

            builder.HasIndex(x => x.ItRequestId).IsUnique();

            builder.Property(e => e.RequestOrder).IsRequired().HasMaxLength(255);

            builder.Property(e => e.SubmittedRowDataJson).IsRequired();

            builder.HasOne(d => d.RequestPendingOn)
                .WithMany(p => p.Request)
                .HasForeignKey(d => d.RequestPendingOnId)
                .HasConstraintName("FK_Request_Request");

            builder.Property(c => c.OnBehalfType)
                       .HasConversion<int>();
        }
    }

}
