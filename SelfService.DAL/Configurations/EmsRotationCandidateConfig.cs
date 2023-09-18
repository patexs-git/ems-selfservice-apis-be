using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class EMSRotationCandidateConfig : IEntityTypeConfiguration<EMSRotationCandidate>
    {
        public void Configure(EntityTypeBuilder<EMSRotationCandidate> builder)
        {
            builder.Property(e => e.Id).ValueGeneratedNever();

            builder.HasOne<EMSRotationCandidateDestination>()
                   .WithOne(e => e.EMSRotationCandidate)
                   .HasForeignKey<EMSRotationCandidateDestination>(e => e.Id)
                   .IsRequired();

            builder.Property(e => e.RequestOrder).HasMaxLength(255);
            builder.Property(e => e.EmployeeId).HasMaxLength(255);
            builder.Property(e => e.EmployeeNameEn).HasMaxLength(255);
            builder.Property(e => e.EmployeeNameAr).HasMaxLength(255);
            builder.Property(e => e.PositionCode).HasMaxLength(255);
            builder.Property(e => e.PositionTitleAr).HasMaxLength(255);
            builder.Property(e => e.PositionTitleEn).HasMaxLength(255);
            builder.Property(e => e.ManagerId).HasMaxLength(255);
            builder.Property(e => e.ManagerNameAr).HasMaxLength(255);
            builder.Property(e => e.ManagerNameEn).HasMaxLength(255);
            builder.Property(e => e.JobCode).HasMaxLength(255);
            builder.Property(e => e.JobTitleAr).HasMaxLength(255);
            builder.Property(e => e.JobTitleEn).HasMaxLength(255);
            builder.Property(e => e.LocationId).HasMaxLength(255);
            builder.Property(e => e.LocationAr).HasMaxLength(255);
            builder.Property(e => e.LocationEn).HasMaxLength(255);
            builder.Property(e => e.SectorId).HasMaxLength(255);
            builder.Property(e => e.SectorAr).HasMaxLength(255);
            builder.Property(e => e.SectorEn).HasMaxLength(255);
            builder.Property(e => e.GeneralDepartmentId).HasMaxLength(255);
            builder.Property(e => e.GeneralDepartmentAr).HasMaxLength(255);
            builder.Property(e => e.GeneralDepartmentEn).HasMaxLength(255);
            builder.Property(e => e.DepartmentId).HasMaxLength(255);
            builder.Property(e => e.DepartmentAr).HasMaxLength(255);
            builder.Property(e => e.DepartmentEn).HasMaxLength(255);
            builder.Property(e => e.DevisionId).HasMaxLength(255);
            builder.Property(e => e.DevisionAr).HasMaxLength(255);
            builder.Property(e => e.DevisionEn).HasMaxLength(255);
            builder.Property(e => e.SectionId).HasMaxLength(255);
            builder.Property(e => e.SectionAr).HasMaxLength(255);
            builder.Property(e => e.SectionEn).HasMaxLength(255);
            builder.Property(e => e.UnitId).HasMaxLength(255);
            builder.Property(e => e.UnitAr).HasMaxLength(255);
            builder.Property(e => e.UnitEn).HasMaxLength(255);
            builder.Property(e => e.Grade).HasMaxLength(255);
            builder.Property(e => e.CategoryAr).HasMaxLength(255);
            builder.Property(e => e.CategoryEn).HasMaxLength(255);
            builder.Property(e => e.Email).HasMaxLength(255);
            builder.Property(e => e.Mobile).HasMaxLength(255);
            builder.Property(e => e.CompensationFocalPoint).HasMaxLength(255);
            builder.Property(e => e.HRBPFocalPoint).HasMaxLength(255);

        }
    }
}
