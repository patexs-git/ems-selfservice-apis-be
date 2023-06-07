using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class TaskConfig : IEntityTypeConfiguration<Task>
    {
        public void Configure(EntityTypeBuilder<Task> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            builder.HasIndex(e => e.RequestId);

            builder.HasIndex(e => e.TaskFormCode);

            builder.HasIndex(e => e.BpmTaskId).IsUnique();
            builder.HasOne(e => e.RequestPendingOn)
                .WithMany(t => t.Task)
                .HasForeignKey(e => e.TaskPendingOnId);

            builder.HasOne(d => d.Request)
                .WithMany(p => p.Tasks)
                .HasForeignKey(d => d.RequestId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            builder.HasOne(d => d.TakenAction)
                .WithMany(p => p.Tasks)
                .HasForeignKey(d => d.TakenActionId)
                .HasConstraintName("FK_Task_Action");

        }
    }
}
