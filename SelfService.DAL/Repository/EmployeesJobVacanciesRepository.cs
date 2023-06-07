using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EmployeesJobVacanciesDTO;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EmployeesJobVacanciesRepository : Repository<EmployeesJobVacancies>, IEmployeesJobVacanciesRepository
    {
        private DbContext _context;
        private SelfServiceDbContext _selfServiceDbContext;
        public EmployeesJobVacanciesRepository(SelfServiceDbContext selfServiceDbContext, DbContext context) : base(context)
        {
            _context = context;
            _selfServiceDbContext = selfServiceDbContext;
        }
        public List<EmployeesJobVacanciesBridgDto> GetEmployeesJobVacancies()
        {
            List<EmployeesJobVacanciesBridgDto> empJobVancesLst = (from emp in _selfServiceDbContext.EmployeeProfile.ToList()
                                                                   join empJobVacancy in _selfServiceDbContext.EmployeesJobVacancies.ToList()
                                                                  on emp.Id equals empJobVacancy.EmployeeId into gj
                                                                   from x in gj.DefaultIfEmpty()
                                                                   select new EmployeesJobVacanciesBridgDto()
                                                                  {
                                                                     Id= emp.Id,
                                                                      EmployeeCode = emp.EmployeeCode ,
                                                                      EmployeeEmail = emp.EmployeeEmail ,
                                                                      EmployeeNameAr = emp.EmployeeNameAr,
                                                                      EmployeeNameEn = emp.EmployeeNameEn,
                                                                      HiringDate = emp.HiringDate,
                                                                       Competency=emp.Competency,
                                                                       JobfamilyId=emp.JobfamilyId,
                                                                       JobfamilyEN=emp.JobfamilyEN,
                                                                       JobfamilyAR=emp.JobfamilyAR,
                                                                       Yearsofexperience=emp.Yearsofexperience,
                                                                       EducationLevelId=emp.EducationLevelId,
                                                                       EducationNameAR=emp.EducationNameAR,
                                                                       EducationNameEN=emp.EducationNameEN,
                                                                       SectorId=emp.SectorId,
                                                                       SectorEN=emp.SectorEN,
                                                                       SectorAR=emp.SectorAR,
                                                                       GeneralDepartmentId=emp.GeneralDepartmentId,
                                                                       GeneralDepartmentEN=emp.GeneralDepartmentEN,
                                                                       GeneralDepartmentAR=emp.GeneralDepartmentAR,
                                                                       DepartmentId=emp.DepartmentId,
                                                                       DepartmentEN=emp.DepartmentEN,
                                                                       DepartmentAR=emp.DepartmentAR,
                                                                       DevisionId=emp.DevisionId,
                                                                       DevisionIdEN=emp.DevisionIdEN,
                                                                       DevisionIdAR=emp.DevisionIdAR,
                                                                       SectionId=emp.SectionId,
                                                                       SectionEN=emp.SectionEN,
                                                                       SectionAR=emp.SectionAR,
                                                                       UnitId=emp.UnitId,
                                                                       UnitEN=emp.UnitEN,
                                                                       UnitAR=emp.UnitAR,
                                                                       JobTitleId=emp.JobTitleId,
                                                                       JobTitleEn=emp.JobTitleEn,
                                                                       JobTitleAr=emp.JobTitleAr,
                                                                      JobVacancyId = (x == null ? (Guid?)null : x.JobVacancyId),
                                                                       IsMatching = (x == null ? null : x.IsMatching),
                                                                       EmpJobVacancyId = (x == null ? (Guid?)null : x.Id)
                                                                   }).ToList();
            return empJobVancesLst;
            
        }
    }
}
