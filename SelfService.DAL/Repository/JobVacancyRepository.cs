using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EmployeesJobVacanciesDTO;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class JobVacancyRepository : Repository<JobVacancy>, IJobVacancyRepository
    {
        private DbContext _context;
        private SelfServiceDbContext _selfServiceDbContext;
        public JobVacancyRepository(DbContext context, SelfServiceDbContext selfServiceDbContext) : base(context)
        {
            _context = context;
            _selfServiceDbContext = selfServiceDbContext;
        }

        public List<JobVacanciesAndSmartMatchSetingDto> GetJobVacancies(int requestOrder)
        {
            List<JobVacanciesAndSmartMatchSetingDto> empJobVancesLst = (from jobVac in _selfServiceDbContext.JobVacancy.ToList()
                                                                   join smartMatchSet in _selfServiceDbContext.ParamAppliedDuringSmartMatchJobConfigurations.ToList()
                                                                  on jobVac.ParamAppliedDuringSmartMatchJobConfigurationsId equals smartMatchSet.Id
                                                                   where jobVac.RequestStatusId == requestOrder && ((DateTime)jobVac.StartDatePosting).Date <= DateTime.Now.Date && ((DateTime)jobVac.EndDatePosting).Date >= DateTime.Now.Date
                                                                        select new JobVacanciesAndSmartMatchSetingDto()
                                                                   {
                                                                       Id = jobVac.Id,
                                                                       Code = jobVac.Code,
                                                                       Company = jobVac.Company,
                                                                       Title = jobVac.Title,
                                                                       RequestStatusId = jobVac.RequestStatusId,
                                                                       LocationId = jobVac.LocationId,
                                                                       LocationAR = jobVac.LocationAR,
                                                                       LocationEN = jobVac.LocationEN,
                                                                       Competency = jobVac.Competency,
                                                                       JobfamilyId = jobVac.JobfamilyId,
                                                                       JobfamilyEN = jobVac.JobfamilyEN,
                                                                       JobfamilyAR = jobVac.JobfamilyAR,
                                                                       Yearsofexperience = jobVac.Yearsofexperience,
                                                                       EducationLevelId = jobVac.EducationLevelId,
                                                                       EducationNameAR = jobVac.EducationNameAR,
                                                                       EducationNameEN = jobVac.EducationNameEN,
                                                                       SectorId = jobVac.SectorId,
                                                                       SectorEN = jobVac.SectorEN,
                                                                       SectorAR = jobVac.SectorAR,
                                                                       GeneralDepartmentId = jobVac.GeneralDepartmentId,
                                                                       GeneralDepartmentEN = jobVac.GeneralDepartmentEN,
                                                                       GeneralDepartmentAR = jobVac.GeneralDepartmentAR,
                                                                       DepartmentId = jobVac.DepartmentId,
                                                                       DepartmentEN = jobVac.DepartmentEN,
                                                                       DepartmentAR = jobVac.DepartmentAR,
                                                                       DevisionId = jobVac.DevisionId,
                                                                       DevisionIdEN = jobVac.DevisionIdEN,
                                                                       DevisionIdAR = jobVac.DevisionIdAR,
                                                                       SectionId = jobVac.SectionId,
                                                                       SectionEN = jobVac.SectionEN,
                                                                       SectionAR = jobVac.SectionAR,
                                                                       UnitId = jobVac.UnitId,
                                                                       UnitEN = jobVac.UnitEN,
                                                                       UnitAR = jobVac.UnitAR,
                                                                       Incumbent= jobVac.Incumbent,
                                                                       JobTitleAR= jobVac.JobTitleAR,
                                                                       JobTitleEN = jobVac.JobTitleEN,
                                                                       JobTitleId = jobVac.JobTitleId,
                                                                       IsCompetency = smartMatchSet.Competency,
                                                                       CompetencyMatchPercentage = smartMatchSet.CompetencyMatchPercentage,
                                                                       NumOfCompetencyForMatching = smartMatchSet.NumOfCompetencyForMatching,
                                                                       Education = smartMatchSet.Education,
                                                                       JobFamily = smartMatchSet.JobFamily,
                                                                       YearsOfExperience = smartMatchSet.YearsOfExperience,
                                                                   }).ToList();
            return empJobVancesLst;

        }

        public async System.Threading.Tasks.Task UpdateRequestFromBPM(Request request)
        {
            if (request == null)
                return;

            var jobVacancyRequest = await _context.Set<JobVacancy>().FirstOrDefaultAsync(c => c.RequestId == request.Id);
            if (jobVacancyRequest == null)
                return;

            // Update Status & RequestPendingOn
            jobVacancyRequest.RequestStatusId = request.StatusId;
            jobVacancyRequest.RequestPendingOnId = request.RequestPendingOnId;
            jobVacancyRequest.ModifiedDate = DateTime.Now;

            _context.Set<JobVacancy>().Update(jobVacancyRequest);
        }

        public async System.Threading.Tasks.Task UpdateRequestStatusFromBPM(Request request)
        {
            if (request == null)
                return;

            var jobVacancyRequest = await _context.Set<JobVacancy>().FirstOrDefaultAsync(c => c.RequestId == request.Id);
            if (jobVacancyRequest == null)
                return;

            jobVacancyRequest.RequestStatusId = request.StatusId;
            jobVacancyRequest.ModifiedDate = DateTime.Now;

            _context.Set<JobVacancy>().Update(jobVacancyRequest);
        }

    }
}
