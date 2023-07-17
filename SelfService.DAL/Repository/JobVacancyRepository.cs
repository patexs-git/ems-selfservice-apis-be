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
using System.Threading;
using Youxel.Dtos;
using SelfService.Domain.Lookup.EMS;
using Newtonsoft.Json;
using SelfService.Domain.DTO.OverviewDashboardDto;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using SelfService.Domain.DTO.LiveDashboardDto;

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
                                                                        where jobVac.RequestStatusId == requestOrder &&
                                                                        ((DateTime)jobVac.StartDatePosting).Date <= DateTime.Now.Date && ((DateTime)jobVac.EndDatePosting).Date >= DateTime.Now.Date
                                                                        select new JobVacanciesAndSmartMatchSetingDto()
                                                                        {
                                                                            Id = jobVac.Id,
                                                                            Code = jobVac.Code,
                                                                            Company = jobVac.Company,
                                                                            Title = jobVac.Title,
                                                                            RequestStatusId = jobVac.RequestStatusId,
                                                                            LocationId = jobVac.LocationCode,
                                                                            LocationAR = jobVac.LocationAR,
                                                                            LocationEN = jobVac.LocationEN,
                                                                            Competency = jobVac.Competency,
                                                                            JobfamilyId = jobVac.JobfamilyCode,
                                                                            JobfamilyEN = jobVac.JobfamilyEN,
                                                                            JobfamilyAR = jobVac.JobfamilyAR,
                                                                            Yearsofexperience = jobVac.Yearsofexperience.Value,
                                                                            Educations = jobVac.Educations,
                                                                            SectorId = jobVac.SectorCode,
                                                                            SectorEN = jobVac.SectorEN,
                                                                            SectorAR = jobVac.SectorAR,
                                                                            GeneralDepartmentId = jobVac.GeneralDepartmentCode,
                                                                            GeneralDepartmentEN = jobVac.GeneralDepartmentEN,
                                                                            GeneralDepartmentAR = jobVac.GeneralDepartmentAR,
                                                                            DepartmentId = jobVac.DepartmentCode,
                                                                            DepartmentEN = jobVac.DepartmentEN,
                                                                            DepartmentAR = jobVac.DepartmentAR,
                                                                            DevisionId = jobVac.DevisionCode,
                                                                            DevisionIdEN = jobVac.DevisionEN,
                                                                            DevisionIdAR = jobVac.DevisionAR,
                                                                            SectionId = jobVac.SectionCode,
                                                                            SectionEN = jobVac.SectionEN,
                                                                            SectionAR = jobVac.SectionAR,
                                                                            UnitId = jobVac.UnitCode,
                                                                            UnitEN = jobVac.UnitEN,
                                                                            UnitAR = jobVac.UnitAR,
                                                                            Incumbent = jobVac.Incumbent,
                                                                            JobTitleAR = jobVac.JobTitleAR,
                                                                            JobTitleEN = jobVac.JobTitleEN,
                                                                            JobTitleId = jobVac.JobTitleCode,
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

        public JobVacanciesAndSmartMatchSetingDto GetJobVacancy(int requestOrder, string jobCode)
        {
           JobVacanciesAndSmartMatchSetingDto jobVancy = (from jobVac in _selfServiceDbContext.JobVacancy.ToList()
                                                                        join smartMatchSet in _selfServiceDbContext.ParamAppliedDuringSmartMatchJobConfigurations.ToList()
                                                                       on jobVac.ParamAppliedDuringSmartMatchJobConfigurationsId equals smartMatchSet.Id
                                                                        where jobVac.RequestStatusId == requestOrder &&
                                                                        ((DateTime)jobVac.StartDatePosting).Date <= DateTime.Now.Date && ((DateTime)jobVac.EndDatePosting).Date >= DateTime.Now.Date&&
                                                                        jobVac.Code== jobCode
                                                                        select new JobVacanciesAndSmartMatchSetingDto()
                                                                        {
                                                                            Id = jobVac.Id,
                                                                            Code = jobVac.Code,
                                                                            Company = jobVac.Company,
                                                                            Title = jobVac.Title,
                                                                            RequestStatusId = jobVac.RequestStatusId,
                                                                            LocationId = jobVac.LocationCode,
                                                                            LocationAR = jobVac.LocationAR,
                                                                            LocationEN = jobVac.LocationEN,
                                                                            Competency = jobVac.Competency,
                                                                            JobfamilyId = jobVac.JobfamilyCode,
                                                                            JobfamilyEN = jobVac.JobfamilyEN,
                                                                            JobfamilyAR = jobVac.JobfamilyAR,
                                                                            Yearsofexperience = jobVac.Yearsofexperience.Value,
                                                                            Educations = jobVac.Educations,
                                                                            SectorId = jobVac.SectorCode,
                                                                            SectorEN = jobVac.SectorEN,
                                                                            SectorAR = jobVac.SectorAR,
                                                                            GeneralDepartmentId = jobVac.GeneralDepartmentCode,
                                                                            GeneralDepartmentEN = jobVac.GeneralDepartmentEN,
                                                                            GeneralDepartmentAR = jobVac.GeneralDepartmentAR,
                                                                            DepartmentId = jobVac.DepartmentCode,
                                                                            DepartmentEN = jobVac.DepartmentEN,
                                                                            DepartmentAR = jobVac.DepartmentAR,
                                                                            DevisionId = jobVac.DevisionCode,
                                                                            DevisionIdEN = jobVac.DevisionEN,
                                                                            DevisionIdAR = jobVac.DevisionAR,
                                                                            SectionId = jobVac.SectionCode,
                                                                            SectionEN = jobVac.SectionEN,
                                                                            SectionAR = jobVac.SectionAR,
                                                                            UnitId = jobVac.UnitCode,
                                                                            UnitEN = jobVac.UnitEN,
                                                                            UnitAR = jobVac.UnitAR,
                                                                            Incumbent = jobVac.Incumbent,
                                                                            JobTitleAR = jobVac.JobTitleAR,
                                                                            JobTitleEN = jobVac.JobTitleEN,
                                                                            JobTitleId = jobVac.JobTitleCode,
                                                                            IsCompetency = smartMatchSet.Competency,
                                                                            CompetencyMatchPercentage = smartMatchSet.CompetencyMatchPercentage,
                                                                            NumOfCompetencyForMatching = smartMatchSet.NumOfCompetencyForMatching,
                                                                            Education = smartMatchSet.Education,
                                                                            JobFamily = smartMatchSet.JobFamily,
                                                                            YearsOfExperience = smartMatchSet.YearsOfExperience,
                                                                        }).FirstOrDefault();
            return jobVancy;

        }

        public async Task<List<dynamic>> CustomNumberOfPostedJobsExport(CustomExcelNumberOfPostedJobsRequest customeExportNumberOfPostedJobsRequest)
        {
            string quertString = "new {" + string.Join(",", customeExportNumberOfPostedJobsRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x => (customeExportNumberOfPostedJobsRequest.StartDatePostingFrom == null || (x.StartDatePosting.Value.Date >= customeExportNumberOfPostedJobsRequest.StartDatePostingFrom.Value.Date)) &&
                    (customeExportNumberOfPostedJobsRequest.StartDatePostingTo == null || (x.StartDatePosting.Value.Date <= customeExportNumberOfPostedJobsRequest.StartDatePostingTo.Value.Date)) &&
                    (customeExportNumberOfPostedJobsRequest.EndDatePostingFrom == null || (x.EndDatePosting.Value.Date >= customeExportNumberOfPostedJobsRequest.EndDatePostingFrom.Value.Date)) &&
                    (customeExportNumberOfPostedJobsRequest.EndDatePostingTo == null || (x.EndDatePosting.Value.Date <= customeExportNumberOfPostedJobsRequest.EndDatePostingTo.Value.Date)) &&

                    (customeExportNumberOfPostedJobsRequest.PositionList == null || !customeExportNumberOfPostedJobsRequest.PositionList.Any() || customeExportNumberOfPostedJobsRequest.PositionList.Contains(x.JobTitleCode)) &&
                    (customeExportNumberOfPostedJobsRequest.LocationList == null || !customeExportNumberOfPostedJobsRequest.LocationList.Any() || customeExportNumberOfPostedJobsRequest.LocationList.Contains(x.JobTitleCode)) &&
                    (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)


            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }

        public async Task<List<dynamic>> CustomNumberOfPositionsClosedExport(CustomNumberOfPositionsClosedRequest customeExportNumberOfPositionsClosedRequest)
        {
            string quertString = "new {" + string.Join(",", customeExportNumberOfPositionsClosedRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x => (customeExportNumberOfPositionsClosedRequest.ClosingDateFrom == null || (x.ClosingDate.Value.Date >= customeExportNumberOfPositionsClosedRequest.ClosingDateFrom.Value.Date)) &&
                   (customeExportNumberOfPositionsClosedRequest.ClosingDateTo == null || (x.ClosingDate.Value.Date <= customeExportNumberOfPositionsClosedRequest.ClosingDateTo.Value.Date)) &&//change created date to close date
                   (customeExportNumberOfPositionsClosedRequest.PositionList == null || !customeExportNumberOfPositionsClosedRequest.PositionList.Any() || customeExportNumberOfPositionsClosedRequest.PositionList.Contains(x.JobTitleCode)) &&
                   (customeExportNumberOfPositionsClosedRequest.LocationList == null || !customeExportNumberOfPositionsClosedRequest.LocationList.Any() || customeExportNumberOfPositionsClosedRequest.LocationList.Contains(x.LocationCode)) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }

        public async Task<List<dynamic>> CustomOpenedVacanciesExportForHiringManager(CustomExportAllOpenedVacanciesRequest customeExportAllOpenedVacanciesRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportAllOpenedVacanciesRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customeExportAllOpenedVacanciesRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x =>
                   x.RequestPendingOn.PendingOnCode == customeExportAllOpenedVacanciesRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 
                  && (!customeExportAllOpenedVacanciesRequest.CreatedDateFrom.HasValue || x.CreatedDate.Value.Date >= customeExportAllOpenedVacanciesRequest.CreatedDateFrom.Value.Date) &&
                   (!customeExportAllOpenedVacanciesRequest.CreatedDateTo.HasValue || x.CreatedDate.Value.Date <= customeExportAllOpenedVacanciesRequest.CreatedDateTo.Value.Date) &&
                   (!customeExportAllOpenedVacanciesRequest.Position.Any() || (customeExportAllOpenedVacanciesRequest.Position.Contains(x.JobTitleEN) || customeExportAllOpenedVacanciesRequest.Position.Contains(x.JobTitleAR))) &&
                   (!customeExportAllOpenedVacanciesRequest.Location.Any() || (customeExportAllOpenedVacanciesRequest.Location.Contains(x.LocationEN) || customeExportAllOpenedVacanciesRequest.Location.Contains(x.LocationAR))) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.New)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomOpenedVacanciesExportForHRBP(CustomExportAllOpenedVacanciesRequest customeExportAllOpenedVacanciesRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportAllOpenedVacanciesRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customeExportAllOpenedVacanciesRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x =>
                   x.RequestPendingOn.PendingOnCode == customeExportAllOpenedVacanciesRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 
                  && (!customeExportAllOpenedVacanciesRequest.CreatedDateFrom.HasValue || x.CreatedDate.Value.Date >= customeExportAllOpenedVacanciesRequest.CreatedDateFrom.Value.Date) &&
                   (!customeExportAllOpenedVacanciesRequest.CreatedDateTo.HasValue || x.CreatedDate.Value.Date <= customeExportAllOpenedVacanciesRequest.CreatedDateTo.Value.Date) &&
                   (!customeExportAllOpenedVacanciesRequest.Position.Any() || (customeExportAllOpenedVacanciesRequest.Position.Contains(x.JobTitleEN) || customeExportAllOpenedVacanciesRequest.Position.Contains(x.JobTitleAR))) &&
                   (!customeExportAllOpenedVacanciesRequest.Location.Any() || (customeExportAllOpenedVacanciesRequest.Location.Contains(x.LocationEN) || customeExportAllOpenedVacanciesRequest.Location.Contains(x.LocationAR))) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.New)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomOpenedVacanciesExportForRecruiter(CustomExportAllOpenedVacanciesRequest customeExportAllOpenedVacanciesRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportAllOpenedVacanciesRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customeExportAllOpenedVacanciesRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x =>
                   x.RequestPendingOn.PendingOnCode == customeExportAllOpenedVacanciesRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 
                  && (!customeExportAllOpenedVacanciesRequest.CreatedDateFrom.HasValue || x.CreatedDate.Value.Date >= customeExportAllOpenedVacanciesRequest.CreatedDateFrom.Value.Date) &&
                   (!customeExportAllOpenedVacanciesRequest.CreatedDateTo.HasValue || x.CreatedDate.Value.Date <= customeExportAllOpenedVacanciesRequest.CreatedDateTo.Value.Date) &&
                   (!customeExportAllOpenedVacanciesRequest.Position.Any() || (customeExportAllOpenedVacanciesRequest.Position.Contains(x.JobTitleEN) || customeExportAllOpenedVacanciesRequest.Position.Contains(x.JobTitleAR))) &&
                   (!customeExportAllOpenedVacanciesRequest.Location.Any() || (customeExportAllOpenedVacanciesRequest.Location.Contains(x.LocationEN) || customeExportAllOpenedVacanciesRequest.Location.Contains(x.LocationAR))) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.New)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomOpenedVacanciesExportForGMOfHiringManager(CustomExportAllOpenedVacanciesRequest customeExportAllOpenedVacanciesRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportAllOpenedVacanciesRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customeExportAllOpenedVacanciesRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x =>
                   x.RequestPendingOn.PendingOnCode == customeExportAllOpenedVacanciesRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 
                  && (!customeExportAllOpenedVacanciesRequest.CreatedDateFrom.HasValue || x.CreatedDate.Value.Date >= customeExportAllOpenedVacanciesRequest.CreatedDateFrom.Value.Date) &&
                   (!customeExportAllOpenedVacanciesRequest.CreatedDateTo.HasValue || x.CreatedDate.Value.Date <= customeExportAllOpenedVacanciesRequest.CreatedDateTo.Value.Date) &&
                   (!customeExportAllOpenedVacanciesRequest.Position.Any() || (customeExportAllOpenedVacanciesRequest.Position.Contains(x.JobTitleEN) || customeExportAllOpenedVacanciesRequest.Position.Contains(x.JobTitleAR))) &&
                   (!customeExportAllOpenedVacanciesRequest.Location.Any() || (customeExportAllOpenedVacanciesRequest.Location.Contains(x.LocationEN) || customeExportAllOpenedVacanciesRequest.Location.Contains(x.LocationAR))) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.New)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomOpenedVacanciesExportForDeputyGovernorOfHiringManager(CustomExportAllOpenedVacanciesRequest customeExportAllOpenedVacanciesRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportAllOpenedVacanciesRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customeExportAllOpenedVacanciesRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x =>
                   x.RequestPendingOn.PendingOnCode == customeExportAllOpenedVacanciesRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 
                  && (!customeExportAllOpenedVacanciesRequest.CreatedDateFrom.HasValue || x.CreatedDate.Value.Date >= customeExportAllOpenedVacanciesRequest.CreatedDateFrom.Value.Date) &&
                   (!customeExportAllOpenedVacanciesRequest.CreatedDateTo.HasValue || x.CreatedDate.Value.Date <= customeExportAllOpenedVacanciesRequest.CreatedDateTo.Value.Date) &&
                   (!customeExportAllOpenedVacanciesRequest.Position.Any() || (customeExportAllOpenedVacanciesRequest.Position.Contains(x.JobTitleEN) || customeExportAllOpenedVacanciesRequest.Position.Contains(x.JobTitleAR))) &&
                   (!customeExportAllOpenedVacanciesRequest.Location.Any() || (customeExportAllOpenedVacanciesRequest.Location.Contains(x.LocationEN) || customeExportAllOpenedVacanciesRequest.Location.Contains(x.LocationAR))) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.New)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomVacanciesRequestedForHiringExportForHiringManager(CustomExportVacanciesRequestedForHiringRequest customeExportVacanciesRequestedForHiringRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportVacanciesRequestedForHiringRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customeExportVacanciesRequestedForHiringRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x => x.RequestPendingOn.PendingOnCode == customeExportVacanciesRequestedForHiringRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (!customeExportVacanciesRequestedForHiringRequest.DateRequestFrom.HasValue || x.CreatedDate.Value.Date >= customeExportVacanciesRequestedForHiringRequest.DateRequestFrom.Value.Date) &&
                   (!customeExportVacanciesRequestedForHiringRequest.DateRequestTo.HasValue || x.CreatedDate.Value.Date <= customeExportVacanciesRequestedForHiringRequest.DateRequestTo.Value.Date) &&

                   (!customeExportVacanciesRequestedForHiringRequest.Position.Any() || (customeExportVacanciesRequestedForHiringRequest.Position.Contains(x.JobTitleEN) || customeExportVacanciesRequestedForHiringRequest.Position.Contains(x.JobTitleAR))) &&
                   (!customeExportVacanciesRequestedForHiringRequest.Location.Any() || (customeExportVacanciesRequestedForHiringRequest.Location.Contains(x.LocationEN) || customeExportVacanciesRequestedForHiringRequest.Location.Contains(x.LocationAR))) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Requested)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomVacanciesRequestedForHiringExportForHRBP(CustomExportVacanciesRequestedForHiringRequest customeExportVacanciesRequestedForHiringRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportVacanciesRequestedForHiringRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customeExportVacanciesRequestedForHiringRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x => x.RequestPendingOn.PendingOnCode == customeExportVacanciesRequestedForHiringRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (!customeExportVacanciesRequestedForHiringRequest.DateRequestFrom.HasValue || x.CreatedDate.Value.Date >= customeExportVacanciesRequestedForHiringRequest.DateRequestFrom.Value.Date) &&
                   (!customeExportVacanciesRequestedForHiringRequest.DateRequestTo.HasValue || x.CreatedDate.Value.Date <= customeExportVacanciesRequestedForHiringRequest.DateRequestTo.Value.Date) &&

                   (!customeExportVacanciesRequestedForHiringRequest.Position.Any() || (customeExportVacanciesRequestedForHiringRequest.Position.Contains(x.JobTitleEN) || customeExportVacanciesRequestedForHiringRequest.Position.Contains(x.JobTitleAR))) &&
                   (!customeExportVacanciesRequestedForHiringRequest.Location.Any() || (customeExportVacanciesRequestedForHiringRequest.Location.Contains(x.LocationEN) || customeExportVacanciesRequestedForHiringRequest.Location.Contains(x.LocationAR))) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Requested)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomVacanciesRequestedForHiringExportForRecruiter(CustomExportVacanciesRequestedForHiringRequest customeExportVacanciesRequestedForHiringRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportVacanciesRequestedForHiringRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customeExportVacanciesRequestedForHiringRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x => x.RequestPendingOn.PendingOnCode == customeExportVacanciesRequestedForHiringRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (!customeExportVacanciesRequestedForHiringRequest.DateRequestFrom.HasValue || x.CreatedDate.Value.Date >= customeExportVacanciesRequestedForHiringRequest.DateRequestFrom.Value.Date) &&
                   (!customeExportVacanciesRequestedForHiringRequest.DateRequestTo.HasValue || x.CreatedDate.Value.Date <= customeExportVacanciesRequestedForHiringRequest.DateRequestTo.Value.Date) &&

                   (!customeExportVacanciesRequestedForHiringRequest.Position.Any() || (customeExportVacanciesRequestedForHiringRequest.Position.Contains(x.JobTitleEN) || customeExportVacanciesRequestedForHiringRequest.Position.Contains(x.JobTitleAR))) &&
                   (!customeExportVacanciesRequestedForHiringRequest.Location.Any() || (customeExportVacanciesRequestedForHiringRequest.Location.Contains(x.LocationEN) || customeExportVacanciesRequestedForHiringRequest.Location.Contains(x.LocationAR))) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Requested)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomVacanciesRequestedForHiringExportForGMOfHiringManager(CustomExportVacanciesRequestedForHiringRequest customeExportVacanciesRequestedForHiringRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportVacanciesRequestedForHiringRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customeExportVacanciesRequestedForHiringRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x => x.RequestPendingOn.PendingOnCode == customeExportVacanciesRequestedForHiringRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (!customeExportVacanciesRequestedForHiringRequest.DateRequestFrom.HasValue || x.CreatedDate.Value.Date >= customeExportVacanciesRequestedForHiringRequest.DateRequestFrom.Value.Date) &&
                   (!customeExportVacanciesRequestedForHiringRequest.DateRequestTo.HasValue || x.CreatedDate.Value.Date <= customeExportVacanciesRequestedForHiringRequest.DateRequestTo.Value.Date) &&

                   (!customeExportVacanciesRequestedForHiringRequest.Position.Any() || (customeExportVacanciesRequestedForHiringRequest.Position.Contains(x.JobTitleEN) || customeExportVacanciesRequestedForHiringRequest.Position.Contains(x.JobTitleAR))) &&
                   (!customeExportVacanciesRequestedForHiringRequest.Location.Any() || (customeExportVacanciesRequestedForHiringRequest.Location.Contains(x.LocationEN) || customeExportVacanciesRequestedForHiringRequest.Location.Contains(x.LocationAR))) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Requested)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomVacanciesRequestedForHiringExportForDeputyGovernorOfHiringManager(CustomExportVacanciesRequestedForHiringRequest customeExportVacanciesRequestedForHiringRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportVacanciesRequestedForHiringRequest.UserEmail).FirstOrDefault();
            string quertString = "new {" + string.Join(",", customeExportVacanciesRequestedForHiringRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x => x.RequestPendingOn.PendingOnCode == customeExportVacanciesRequestedForHiringRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (!customeExportVacanciesRequestedForHiringRequest.DateRequestFrom.HasValue || x.CreatedDate.Value.Date >= customeExportVacanciesRequestedForHiringRequest.DateRequestFrom.Value.Date) &&
                   (!customeExportVacanciesRequestedForHiringRequest.DateRequestTo.HasValue || x.CreatedDate.Value.Date <= customeExportVacanciesRequestedForHiringRequest.DateRequestTo.Value.Date) &&

                   (!customeExportVacanciesRequestedForHiringRequest.Position.Any() || (customeExportVacanciesRequestedForHiringRequest.Position.Contains(x.JobTitleEN) || customeExportVacanciesRequestedForHiringRequest.Position.Contains(x.JobTitleAR))) &&
                   (!customeExportVacanciesRequestedForHiringRequest.Location.Any() || (customeExportVacanciesRequestedForHiringRequest.Location.Contains(x.LocationEN) || customeExportVacanciesRequestedForHiringRequest.Location.Contains(x.LocationAR))) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Requested)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomVacanciesPostedExportForHiringManager(CustomExportVacanciesPostedRequest customeExportVacanciesPostedRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportVacanciesPostedRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customeExportVacanciesPostedRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x => x.RequestPendingOn.PendingOnCode == customeExportVacanciesPostedRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (customeExportVacanciesPostedRequest.DateOfPostingFrom == null || (x.StartDatePosting.Value.Date >= customeExportVacanciesPostedRequest.DateOfPostingFrom.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfPostingTo == null || (x.StartDatePosting.Value.Date <= customeExportVacanciesPostedRequest.DateOfPostingTo.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfCloseFrom == null || (x.EndDatePosting.Value.Date >= customeExportVacanciesPostedRequest.DateOfCloseFrom.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfCloseTo == null || (x.EndDatePosting.Value.Date <= customeExportVacanciesPostedRequest.DateOfCloseTo.Value.Date)) &&

                    (!customeExportVacanciesPostedRequest.Position.Any() || (customeExportVacanciesPostedRequest.Position.Contains(x.JobTitleEN) || customeExportVacanciesPostedRequest.Position.Contains(x.JobTitleAR))) &&
                    (!customeExportVacanciesPostedRequest.Location.Any() || (customeExportVacanciesPostedRequest.Location.Contains(x.LocationEN) || customeExportVacanciesPostedRequest.Location.Contains(x.LocationAR))) &&
                    (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomVacanciesPostedExportForHRBP(CustomExportVacanciesPostedRequest customeExportVacanciesPostedRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportVacanciesPostedRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customeExportVacanciesPostedRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x => x.RequestPendingOn.PendingOnCode == customeExportVacanciesPostedRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (customeExportVacanciesPostedRequest.DateOfPostingFrom == null || (x.StartDatePosting.Value.Date >= customeExportVacanciesPostedRequest.DateOfPostingFrom.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfPostingTo == null || (x.StartDatePosting.Value.Date <= customeExportVacanciesPostedRequest.DateOfPostingTo.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfCloseFrom == null || (x.EndDatePosting.Value.Date >= customeExportVacanciesPostedRequest.DateOfCloseFrom.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfCloseTo == null || (x.EndDatePosting.Value.Date <= customeExportVacanciesPostedRequest.DateOfCloseTo.Value.Date)) &&

                    (!customeExportVacanciesPostedRequest.Position.Any() || (customeExportVacanciesPostedRequest.Position.Contains(x.JobTitleEN) || customeExportVacanciesPostedRequest.Position.Contains(x.JobTitleAR))) &&
                    (!customeExportVacanciesPostedRequest.Location.Any() || (customeExportVacanciesPostedRequest.Location.Contains(x.LocationEN) || customeExportVacanciesPostedRequest.Location.Contains(x.LocationAR))) &&
                    (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomVacanciesPostedExportForRecruiter(CustomExportVacanciesPostedRequest customeExportVacanciesPostedRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportVacanciesPostedRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customeExportVacanciesPostedRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x => x.RequestPendingOn.PendingOnCode == customeExportVacanciesPostedRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (customeExportVacanciesPostedRequest.DateOfPostingFrom == null || (x.StartDatePosting.Value.Date >= customeExportVacanciesPostedRequest.DateOfPostingFrom.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfPostingTo == null || (x.StartDatePosting.Value.Date <= customeExportVacanciesPostedRequest.DateOfPostingTo.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfCloseFrom == null || (x.EndDatePosting.Value.Date >= customeExportVacanciesPostedRequest.DateOfCloseFrom.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfCloseTo == null || (x.EndDatePosting.Value.Date <= customeExportVacanciesPostedRequest.DateOfCloseTo.Value.Date)) &&

                    (!customeExportVacanciesPostedRequest.Position.Any() || (customeExportVacanciesPostedRequest.Position.Contains(x.JobTitleEN) || customeExportVacanciesPostedRequest.Position.Contains(x.JobTitleAR))) &&
                    (!customeExportVacanciesPostedRequest.Location.Any() || (customeExportVacanciesPostedRequest.Location.Contains(x.LocationEN) || customeExportVacanciesPostedRequest.Location.Contains(x.LocationAR))) &&
                    (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomVacanciesPostedExportForGMOfHiringManager(CustomExportVacanciesPostedRequest customeExportVacanciesPostedRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportVacanciesPostedRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customeExportVacanciesPostedRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x => x.RequestPendingOn.PendingOnCode == customeExportVacanciesPostedRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (customeExportVacanciesPostedRequest.DateOfPostingFrom == null || (x.StartDatePosting.Value.Date >= customeExportVacanciesPostedRequest.DateOfPostingFrom.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfPostingTo == null || (x.StartDatePosting.Value.Date <= customeExportVacanciesPostedRequest.DateOfPostingTo.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfCloseFrom == null || (x.EndDatePosting.Value.Date >= customeExportVacanciesPostedRequest.DateOfCloseFrom.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfCloseTo == null || (x.EndDatePosting.Value.Date <= customeExportVacanciesPostedRequest.DateOfCloseTo.Value.Date)) &&

                    (!customeExportVacanciesPostedRequest.Position.Any() || (customeExportVacanciesPostedRequest.Position.Contains(x.JobTitleEN) || customeExportVacanciesPostedRequest.Position.Contains(x.JobTitleAR))) &&
                    (!customeExportVacanciesPostedRequest.Location.Any() || (customeExportVacanciesPostedRequest.Location.Contains(x.LocationEN) || customeExportVacanciesPostedRequest.Location.Contains(x.LocationAR))) &&
                    (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomVacanciesPostedExportForDeputyGovernorOfHiringManager(CustomExportVacanciesPostedRequest customeExportVacanciesPostedRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeExportVacanciesPostedRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customeExportVacanciesPostedRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x => x.RequestPendingOn.PendingOnCode == customeExportVacanciesPostedRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (customeExportVacanciesPostedRequest.DateOfPostingFrom == null || (x.StartDatePosting.Value.Date >= customeExportVacanciesPostedRequest.DateOfPostingFrom.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfPostingTo == null || (x.StartDatePosting.Value.Date <= customeExportVacanciesPostedRequest.DateOfPostingTo.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfCloseFrom == null || (x.EndDatePosting.Value.Date >= customeExportVacanciesPostedRequest.DateOfCloseFrom.Value.Date)) &&
                    (customeExportVacanciesPostedRequest.DateOfCloseTo == null || (x.EndDatePosting.Value.Date <= customeExportVacanciesPostedRequest.DateOfCloseTo.Value.Date)) &&

                    (!customeExportVacanciesPostedRequest.Position.Any() || (customeExportVacanciesPostedRequest.Position.Contains(x.JobTitleEN) || customeExportVacanciesPostedRequest.Position.Contains(x.JobTitleAR))) &&
                    (!customeExportVacanciesPostedRequest.Location.Any() || (customeExportVacanciesPostedRequest.Location.Contains(x.LocationEN) || customeExportVacanciesPostedRequest.Location.Contains(x.LocationAR))) &&
                    (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomAppsInRecruiterScreeningStageExportForHRBP(CustomExportAppsInRecruiterScreeningStageRequest customeAppsInRecruiterScreeningStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeAppsInRecruiterScreeningStageRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customeAppsInRecruiterScreeningStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x => x.RequestPendingOn.PendingOnCode == customeAppsInRecruiterScreeningStageRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (customeAppsInRecruiterScreeningStageRequest.ScreeningStartDateFrom == null || (x.EndDatePosting.Value.Date >= customeAppsInRecruiterScreeningStageRequest.ScreeningStartDateFrom.Value.Date)) &&
                    (customeAppsInRecruiterScreeningStageRequest.ScreeningStartDateTo == null || (x.EndDatePosting.Value.Date <= customeAppsInRecruiterScreeningStageRequest.ScreeningStartDateTo.Value.Date)) &&
                    (!customeAppsInRecruiterScreeningStageRequest.Position.Any() || (customeAppsInRecruiterScreeningStageRequest.Position.Contains(x.JobTitleEN) || customeAppsInRecruiterScreeningStageRequest.Position.Contains(x.JobTitleAR))) &&
                    (!customeAppsInRecruiterScreeningStageRequest.Location.Any() || (customeAppsInRecruiterScreeningStageRequest.Location.Contains(x.LocationEN) || customeAppsInRecruiterScreeningStageRequest.Location.Contains(x.LocationAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }
        public async Task<List<dynamic>> CustomAppsInRecruiterScreeningStageExportForRecruiter(CustomExportAppsInRecruiterScreeningStageRequest customeAppsInRecruiterScreeningStageRequest)
        {
            var emp = _selfServiceDbContext.EmployeeProfile.Where(x => x.EmployeeEmail == customeAppsInRecruiterScreeningStageRequest.UserEmail).FirstOrDefault();

            string quertString = "new {" + string.Join(",", customeAppsInRecruiterScreeningStageRequest.dataCustomeLst) + "}";
            var JobAppCustomList = _selfServiceDbContext.JobVacancy.Where(x => x.RequestPendingOn.PendingOnCode == customeAppsInRecruiterScreeningStageRequest.RoleCode &&
                   (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
               (x.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
               (x.DevisionCode == null && emp.DevisionCode == null) ||
               (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
               (x.SectionCode == null && emp.SectionCode == null) ||
               (x.SectionCode != null && emp.SectionCode == null)) && // end section condition
              ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
              (x.UnitCode == null && emp.UnitCode == null) ||
              (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels 

            && (customeAppsInRecruiterScreeningStageRequest.ScreeningStartDateFrom == null || (x.EndDatePosting.Value.Date >= customeAppsInRecruiterScreeningStageRequest.ScreeningStartDateFrom.Value.Date)) &&
                    (customeAppsInRecruiterScreeningStageRequest.ScreeningStartDateTo == null || (x.EndDatePosting.Value.Date <= customeAppsInRecruiterScreeningStageRequest.ScreeningStartDateTo.Value.Date)) &&
                    (!customeAppsInRecruiterScreeningStageRequest.Position.Any() || (customeAppsInRecruiterScreeningStageRequest.Position.Contains(x.JobTitleEN) || customeAppsInRecruiterScreeningStageRequest.Position.Contains(x.JobTitleAR))) &&
                    (!customeAppsInRecruiterScreeningStageRequest.Location.Any() || (customeAppsInRecruiterScreeningStageRequest.Location.Contains(x.LocationEN) || customeAppsInRecruiterScreeningStageRequest.Location.Contains(x.LocationAR)))

            ).Select(quertString).ToDynamicList();

            return JobAppCustomList;
        }

    }
}
