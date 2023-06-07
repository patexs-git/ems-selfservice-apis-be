using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class TaskActionConfig : IEntityTypeConfiguration<TaskAction>
    {
        public void Configure(EntityTypeBuilder<TaskAction> builder)
        {
            builder.HasIndex(e => e.ActionId);

            builder.HasIndex(e => e.TaskId);

            builder.Property(e => e.Id).ValueGeneratedNever();

            builder.HasOne(d => d.Action)
                .WithMany(p => p.TaskActions)
                .HasForeignKey(d => d.ActionId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            builder.HasOne(d => d.Task)
                .WithMany(p => p.TaskActions)
                .HasForeignKey(d => d.TaskId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        }
    }
}
