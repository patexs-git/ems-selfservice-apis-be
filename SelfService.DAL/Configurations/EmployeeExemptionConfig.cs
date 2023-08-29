using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Configurations
{
    public class EmployeeExemptionConfig : IEntityTypeConfiguration<EmployeeExemption>
    {
        public void Configure(EntityTypeBuilder<EmployeeExemption> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            builder.Property(e => e.EmployeeId).HasMaxLength(255);
            builder.Property(e => e.EmployeeNameEn).HasMaxLength(255);
            builder.Property(e => e.EmployeeNameAr).HasMaxLength(255);
            builder.Property(e => e.JobCode).HasMaxLength(255);
            builder.Property(e => e.JobTitleEn).HasMaxLength(255);
            builder.Property(e => e.JobTitleAr).HasMaxLength(255);
            builder.Property(e => e.LocationId).HasMaxLength(255);
            builder.Property(e => e.LocationEn).HasMaxLength(255);
            builder.Property(e => e.LocationAr).HasMaxLength(255);
            builder.Property(e => e.SectorId).HasMaxLength(255);
            builder.Property(e => e.SectorEn).HasMaxLength(255);
            builder.Property(e => e.SectorAr).HasMaxLength(255);
            builder.Property(e => e.GeneralDepartmentId).HasMaxLength(255);
            builder.Property(e => e.GeneralDepartmentEn).HasMaxLength(255);
            builder.Property(e => e.GeneralDepartmentAr).HasMaxLength(255);
            builder.Property(e => e.DepartmentId).HasMaxLength(255);
            builder.Property(e => e.DepartmentEn).HasMaxLength(255);
            builder.Property(e => e.DepartmentAr).HasMaxLength(255);
            builder.Property(e => e.DivisionId).HasMaxLength(255);
            builder.Property(e => e.DivisionEn).HasMaxLength(255);
            builder.Property(e => e.DivisionAr).HasMaxLength(255);
            builder.Property(e => e.SectionId).HasMaxLength(255);
            builder.Property(e => e.SectionEn).HasMaxLength(255);
            builder.Property(e => e.SectionAr).HasMaxLength(255);
            builder.Property(e => e.UnitId).HasMaxLength(255);
            builder.Property(e => e.UnitEn).HasMaxLength(255);
            builder.Property(e => e.UnitAr).HasMaxLength(255);
            builder.Property(e => e.CreatedById).HasMaxLength(255);
            builder.Property(e => e.ModifiedById).HasMaxLength(255);
        }
    }
}
