using MoreLinq;
using SelfService.Entities.Entities;
using SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageTimeOfServiceInZatcaService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageYearsOfExperienceService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.AverageTimeOfClosingPositionsService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfApplicationsService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfJobsPostedService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsClosedWithoutFilledService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsFilledUsingJobPostingService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfApplPerCurrentSectorService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerCurrentLocationService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerFutureLocationService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumberOfAppPerFutureSectorService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumOfAppRejectedByCurrentManagerService.Dto;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumOfRejectedAppByBusinessService.Dto;
using SelfService.Services.Services.JobApplication.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig

    {
        public void OverviewDashboardProfile()
        {
            #region total number of applications

            CreateMap<JobApplication, GetFilterNumberOfApplicationsResponse>()

                     .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))

                     .ForMember(dest => dest.VacancyId, opt => opt.MapFrom(src => src.JobVacancy.Id))

                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrenSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))

                      .ForMember(dest => dest.JobAppCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))
                      .ForMember(dest => dest.JobVacEndingPostingDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy", null) : src.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))

                      .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr))
                      .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.RequestStatus.StatusCode));

            CreateMap<JobApplication, ExcelNumberOfApplicationsResponse>()

                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrenSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))

                      .ForMember(dest => dest.JobAppCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))
                      .ForMember(dest => dest.JobVacEndingPostingDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy", null) : src.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))

                      .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr));

            #endregion

            #region total number of job posted

            CreateMap<JobVacancy, GetFilterNumberOfJobsPostedResponse>()

                     .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))

                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.Code + "-" + src.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.Code + "-" + src.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.LocationEN))

                     .ForMember(dest => dest.DepartmentAr, opt => opt.MapFrom(src => src.DepartmentAR))
                     .ForMember(dest => dest.DepartmentEn, opt => opt.MapFrom(src => src.DepartmentEN))

                     .ForMember(dest => dest.GeneralDepartmentAr, opt => opt.MapFrom(src => src.GeneralDepartmentAR))
                     .ForMember(dest => dest.GeneralDepartmentEn, opt => opt.MapFrom(src => src.GeneralDepartmentEN))


                     .ForMember(dest => dest.HRBPName, opt => opt.MapFrom(src => src.HRBPEmail.Contains('@') ? src.HRBPEmail.Substring(0,src.HRBPEmail.IndexOf('@')) : src.HRBPEmail))
                     //.ForMember(dest => dest.HRBPName, opt => opt.MapFrom(src => src.HRBPEmail))

                     .ForMember(dest => dest.PostingStatusAr, opt => opt.MapFrom(src => src.PostingStatusAR))
                     .ForMember(dest => dest.PostingStatusEn, opt => opt.MapFrom(src => src.PostingStatusEN))

                     .ForMember(dest => dest.EndDatePosting, opt => opt.MapFrom(src => src.EndDatePosting.HasValue ? 
                                                                                        (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ?
                                                                                        src.EndDatePosting.Value.ToString("dd MMM yyyy", null) : 
                                                                                        src.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))) : null))

                     .ForMember(dest => dest.StartDatePosting, opt => opt.MapFrom(src => src.StartDatePosting.HasValue ?
                                                                                        (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ?
                                                                                        src.StartDatePosting.Value.ToString("dd MMM yyyy", null) :
                                                                                        src.StartDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))): null))

                     .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr))
                     .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.RequestStatus.StatusCode))
                     .ForMember(dest => dest.HiringManNameEn, opt => opt.MapFrom(src => src.HiringMangerFullNameEn))
                     .ForMember(dest => dest.HiringManNameAr, opt => opt.MapFrom(src => src.HiringMangerFullNameAr));

            CreateMap<JobVacancy, ExcelNumberOfJobsPostedResponse>()

                   .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.Code + "-" + src.JobTitleAR))
                   .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.Code + "-" + src.JobTitleEN))
                   .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.SectorAR))
                   .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.SectorEN))
                   .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.LocationAR))
                   .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.LocationEN))
                   .ForMember(dest => dest.DepartmentAr, opt => opt.MapFrom(src => src.DepartmentAR))
                   .ForMember(dest => dest.DepartmentEn, opt => opt.MapFrom(src => src.DepartmentEN))
                   .ForMember(dest => dest.GeneralDepartmentAr, opt => opt.MapFrom(src => src.GeneralDepartmentAR))
                   .ForMember(dest => dest.GeneralDepartmentEn, opt => opt.MapFrom(src => src.GeneralDepartmentEN))
                   .ForMember(dest => dest.HRBPName, opt => opt.MapFrom(src => src.HRBPEmail/*.Substring(0, src.HRBPEmail.IndexOf('@'))*/))
                   .ForMember(dest => dest.PostingStatusAr, opt => opt.MapFrom(src => src.PostingStatusAR))
                   .ForMember(dest => dest.PostingStatusEn, opt => opt.MapFrom(src => src.PostingStatusEN))

                   .ForMember(dest => dest.EndDatePosting, opt => opt.MapFrom(src =>
                        src.EndDatePosting != null ?
                        (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ?
                            src.EndDatePosting.Value.ToString("dd MMM yyyy", null) :
                            src.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE")))
                        : null))

                   .ForMember(dest => dest.StartDatePosting, opt => opt.MapFrom(src =>
                        src.StartDatePosting != null ?
                        (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ?
                            src.StartDatePosting.Value.ToString("dd MMM yyyy", null) :
                            src.StartDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE")))
                        : null))

            .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr));

            #endregion


            #region NumberOfPositionsFilledUsingJobPostingService

            CreateMap<JobApplication, GetFilterPositionsFilledUsingJobPostingResponse>()

                     .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))

                     .ForMember(dest => dest.VacancyId, opt => opt.MapFrom(src => src.JobVacancy.Id))

                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                     .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))
                     .ForMember(dest => dest.DepartmentAr, opt => opt.MapFrom(src => src.JobVacancy.DepartmentAR))
                     .ForMember(dest => dest.DepartmentEn, opt => opt.MapFrom(src => src.JobVacancy.DepartmentEN))

                     .ForMember(dest => dest.GeneralDepartmentAr, opt => opt.MapFrom(src => src.JobVacancy.GeneralDepartmentAR))
                     .ForMember(dest => dest.GeneralDepartmentEn, opt => opt.MapFrom(src => src.JobVacancy.GeneralDepartmentEN))

                     .ForMember(dest => dest.PreviousEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.PreviousLocationAR))
                     .ForMember(dest => dest.PreviousEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.PreviousLocationEN))

                     .ForMember(dest => dest.PreviousEmployeeJobTitlAr, opt => opt.MapFrom(src => src.EmployeeProfile.PreviousPositionAR))
                     .ForMember(dest => dest.PreviousEmployeeJobTitlEn, opt => opt.MapFrom(src => src.EmployeeProfile.PreviousPositionEN))

                     .ForMember(dest => dest.PreviousEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.PreviousSectorAR))
                     .ForMember(dest => dest.PreviousEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.PreviousSectorEN))

                    //change created date to EffectiveDate
                    .ForMember(dest => dest.EffectiveDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))

                   .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobVacancy.RequestStatus.NameEn : src.JobVacancy.RequestStatus.NameAr))
                   .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.JobVacancy.RequestStatus.StatusCode));


            CreateMap<JobApplication, ExcelPositionsFilledUsingJobPostingResponse>()

                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                     .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))
                     .ForMember(dest => dest.DepartmentAr, opt => opt.MapFrom(src => src.JobVacancy.DepartmentAR))
                     .ForMember(dest => dest.DepartmentEn, opt => opt.MapFrom(src => src.JobVacancy.DepartmentEN))

                     .ForMember(dest => dest.GeneralDepartmentAr, opt => opt.MapFrom(src => src.JobVacancy.GeneralDepartmentAR))
                     .ForMember(dest => dest.GeneralDepartmentEn, opt => opt.MapFrom(src => src.JobVacancy.GeneralDepartmentEN))

                     .ForMember(dest => dest.PreviousEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.PreviousLocationAR))
                     .ForMember(dest => dest.PreviousEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.PreviousLocationEN))

                     .ForMember(dest => dest.PreviousEmployeeJobTitlAr, opt => opt.MapFrom(src => src.EmployeeProfile.PreviousPositionAR))
                     .ForMember(dest => dest.PreviousEmployeeJobTitlEn, opt => opt.MapFrom(src => src.EmployeeProfile.PreviousPositionEN))

                     .ForMember(dest => dest.PreviousEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.PreviousSectorAR))
                     .ForMember(dest => dest.PreviousEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.PreviousSectorEN))

                    //change created date to EffectiveDate
                    .ForMember(dest => dest.EffectiveDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))


                    .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobVacancy.RequestStatus.NameEn : src.JobVacancy.RequestStatus.NameAr));

            #endregion


            #region NumberOfPositionsClosedWithoutFilledService

            CreateMap<JobVacancy, GetFilterNumberOfPositionsClosedResponse>()

                     .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))

                     //.ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))
                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.Code + "-" + src.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.Code + "-" + src.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.LocationEN))

                     .ForMember(dest => dest.DepartmentAr, opt => opt.MapFrom(src => src.DepartmentAR))
                     .ForMember(dest => dest.DepartmentEn, opt => opt.MapFrom(src => src.DepartmentEN))

                     .ForMember(dest => dest.GeneralDepartmentAr, opt => opt.MapFrom(src => src.GeneralDepartmentAR))
                     .ForMember(dest => dest.GeneralDepartmentEn, opt => opt.MapFrom(src => src.GeneralDepartmentEN))

                     .ForMember(dest => dest.JobVacancyCloseDate, opt => 
                        opt.MapFrom(src => src.ClosingDate.HasValue ? Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? 
                                           src.ClosingDate.Value.ToString("dd MMM yyyy") :
                                           src.ClosingDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE")) : null))

                     .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr))
                     .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.RequestStatus.StatusCode));

            CreateMap<JobVacancy, ExcelNumberOfPositionsClosedResponse>()

                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.Code + "-" + src.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.Code + "-" + src.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.LocationEN))

                     .ForMember(dest => dest.DepartmentAr, opt => opt.MapFrom(src => src.DepartmentAR))
                     .ForMember(dest => dest.DepartmentEn, opt => opt.MapFrom(src => src.DepartmentEN))

                     .ForMember(dest => dest.GeneralDepartmentAr, opt => opt.MapFrom(src => src.GeneralDepartmentAR))
                     .ForMember(dest => dest.GeneralDepartmentEn, opt => opt.MapFrom(src => src.GeneralDepartmentEN))

                     .ForMember(dest => dest.JobVacancyCloseDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.ClosingDate.Value.ToString("dd MMM yyyy", null) : src.ClosingDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))


                     .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr));

            #endregion


            #region AverageTimeOfClosingPositions

            CreateMap<JobApplication, GetFilterAverageTimeOfClosingPositionsResponse>()

                     .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))

                     .ForMember(dest => dest.VacancyId, opt => opt.MapFrom(src => src.JobVacancy.Id))

                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.DepartmentAr, opt => opt.MapFrom(src => src.JobVacancy.DepartmentAR))
                     .ForMember(dest => dest.DepartmentEn, opt => opt.MapFrom(src => src.JobVacancy.DepartmentEN))

                     .ForMember(dest => dest.GeneralDepartmentAr, opt => opt.MapFrom(src => src.JobVacancy.GeneralDepartmentAR))
                     .ForMember(dest => dest.GeneralDepartmentEn, opt => opt.MapFrom(src => src.JobVacancy.GeneralDepartmentEN))

                     .ForMember(dest => dest.JobVacancyCloseDate, opt => opt.MapFrom(src => src.JobVacancy.ClosingDate.HasValue ? (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ?
                                                                                            src.JobVacancy.ClosingDate.Value.ToString("dd MMM yyyy", null) :
                                                                                            src.JobVacancy.ClosingDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))) : null))

                     .ForMember(dest => dest.TotalNumberOfDays, opt => opt.MapFrom(src => src.JobVacancy.ClosingDate.HasValue ? src.JobVacancy.ClosingDate.Value.Subtract(src.JobVacancy.Request.CreatedDate).Days : 0))


                     .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobVacancy.RequestStatus.NameEn : src.JobVacancy.RequestStatus.NameAr))

                     .ForMember(dest => dest.JobAppStatusFilledEn, opt => opt.MapFrom(src => src.IsApplicationAccepted == true ? "Filled" : "Not Filled"))
                     .ForMember(dest => dest.JobAppStatusFilledAr, opt => opt.MapFrom(src => src.IsApplicationAccepted == true ? "مملوء" : "غير مملوء"))

                     .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.JobVacancy.RequestStatus.StatusCode))

                     .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.JobVacancy.RequestStatus.Id))
                     .ForMember(dest => dest.StatusEn, opt => opt.MapFrom(src => src.JobVacancy.RequestStatus.NameEn))
                     .ForMember(dest => dest.StatusAr, opt => opt.MapFrom(src => src.JobVacancy.RequestStatus.NameAr));

            CreateMap<JobApplication, ExcelAverageTimeOfClosingPositionsResponse>()

                      .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.DepartmentAr, opt => opt.MapFrom(src => src.JobVacancy.DepartmentAR))
                     .ForMember(dest => dest.DepartmentEn, opt => opt.MapFrom(src => src.JobVacancy.DepartmentEN))

                     .ForMember(dest => dest.GeneralDepartmentAr, opt => opt.MapFrom(src => src.JobVacancy.GeneralDepartmentAR))
                     .ForMember(dest => dest.GeneralDepartmentEn, opt => opt.MapFrom(src => src.JobVacancy.GeneralDepartmentEN))

                     .ForMember(dest => dest.JobVacancyCloseDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobVacancy.ClosingDate.Value.ToString("dd MMM yyyy", null) : src.JobVacancy.ClosingDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))
                     .ForMember(dest => dest.TotalNumberOfDays, opt => opt.MapFrom(src => src.JobVacancy.ClosingDate.Value.Subtract(src.JobVacancy.Request.CreatedDate).Days))


                     .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobVacancy.RequestStatus.NameEn : src.JobVacancy.RequestStatus.NameAr));

            #endregion

            #region ApplicantsAverageYearsOfExperienceService

            CreateMap<JobApplication, GetFilterApplicantsAvgYearsOfExpResponse>()

                     .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))

                     .ForMember(dest => dest.VacancyId, opt => opt.MapFrom(src => src.JobVacancy.Id))

                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src=> src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src=> src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))
                     .ForMember(dest => dest.Yearsofexperience, opt => opt.MapFrom(src => src.EmployeeProfile.TotalYearsOfExperience))

                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))

                     .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobVacancy.RequestStatus.NameEn : src.JobVacancy.RequestStatus.NameAr))
                     
                     .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.RequestStatus.StatusCode))
                    
                     .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.RequestStatus.Id))
                     .ForMember(dest => dest.StatusEn, opt => opt.MapFrom(src => src.RequestStatus.NameEn))
                     .ForMember(dest => dest.StatusAr, opt => opt.MapFrom(src => src.RequestStatus.NameAr));

            CreateMap<JobApplication, ExcelApplicantsAvgYearsOfExpResponse>()



                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))
                     .ForMember(dest => dest.Yearsofexperience, opt => opt.MapFrom(src => src.EmployeeProfile.TotalYearsOfExperience))

                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))

                     .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr));

            #endregion

            #region ApplicantsAverageTimeOfServiceInZatca

            CreateMap<JobApplication, GetFilterApplicantsAvgTimeOfServiceInZatcaResponse>()

                     .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))
                     .ForMember(dest => dest.VacancyId, opt => opt.MapFrom(src => src.JobVacancy.Id))

                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))

                     .ForMember(dest => dest.TimeOfServiceInZatca, opt => opt.MapFrom(src => Math.Round(Convert.ToDecimal((src.Request.CreatedDate - src.EmployeeProfile.HiringDate).Days / 360) , 1)))

                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))

                     .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.JobVacancy.RequestStatus.NameEn : src.JobVacancy.RequestStatus.NameAr))
                      
                     .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.RequestStatus.StatusCode))
                     .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.RequestStatus.Id))
                     .ForMember(dest => dest.StatusEn, opt => opt.MapFrom(src => src.RequestStatus.NameEn))
                     .ForMember(dest => dest.StatusAr, opt => opt.MapFrom(src => src.RequestStatus.NameAr));

            CreateMap<JobApplication, ExcelApplicantsAvgTimeOfServiceInZatcaResponse>()



                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))
                     .ForMember(dest => dest.TimeOfServiceInZatca, opt => opt.MapFrom(src => src.Request.CreatedDate.Year - (src.EmployeeProfile.HiringDate.Year)))

                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))

                     .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr));

            #endregion

            #region Total Number Of Applications Rejected By The Business

            CreateMap<JobApplication, GetFilterTotalNumOfRejectedAppByBusinessResponse>()

                     .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))
                     .ForMember(dest => dest.VacancyId, opt => opt.MapFrom(src => src.JobVacancy.Id))

                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))

                     .ForMember(dest => dest.RejectedByAr, opt => opt.MapFrom(src => src.RejectedByNameAr))
                     .ForMember(dest => dest.RejectedByEn, opt => opt.MapFrom(src => src.RejectedByNameEn))

                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))));



            CreateMap<JobApplication, ExcelTotalNumOfRejectedAppByBusinessResponse>()



                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))

                     .ForMember(dest => dest.RejectedByAr, opt => opt.MapFrom(src => src.RejectedByNameAr))
                     .ForMember(dest => dest.RejectedByEn, opt => opt.MapFrom(src => src.RejectedByNameEn))

                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))));


            #endregion

            #region TotalNumberOfApplicationsRejectedByCurrentManager

            CreateMap<JobApplication, GetFilterTotalNumOfRejectedAppByCurrentManagerResponse>()

                     .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))
                     .ForMember(dest => dest.VacancyId, opt => opt.MapFrom(src => src.JobVacancy.Id))
                     
                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))

                     .ForMember(dest => dest.RejectedByAr, opt => opt.MapFrom(src => src.RejectedByNameAr))
                     .ForMember(dest => dest.RejectedByEn, opt => opt.MapFrom(src => src.RejectedByNameEn))

                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))));



            CreateMap<JobApplication, ExcelTotalNumOfRejectedAppByCurrentManagerResponse>()



                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))

                     .ForMember(dest => dest.RejectedByAr, opt => opt.MapFrom(src => src.RejectedByNameAr))
                     .ForMember(dest => dest.RejectedByEn, opt => opt.MapFrom(src => src.RejectedByNameEn))

                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))));


            #endregion

            #region TotalNumberOfApplicationPerCurrentSector

            CreateMap<JobApplication, GetFilterNumOfApplPerCurrentSectorResponse>()

                     .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))
                     .ForMember(dest => dest.VacancyId, opt => opt.MapFrom(src => src.JobVacancy.Id))

                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))


                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))
                      .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.RequestStatus.Id))
                       .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.RequestStatus.StatusCode))
                        .ForMember(dest => dest.StatusEn, opt => opt.MapFrom(src => src.RequestStatus.NameEn))
                         .ForMember(dest => dest.StatusAr, opt => opt.MapFrom(src => src.RequestStatus.NameAr));

            CreateMap<JobApplication, ExcelNumOfApplPerCurrentSectorResponse>()



                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))

                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))

                     .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr));

            #endregion

            #region TotalNumberOfApplicationPerCurrentLocation

            CreateMap<JobApplication, GetFilterNumOfAppPerCurrentLocationResponse>()

                     .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))
                     .ForMember(dest => dest.VacancyId, opt => opt.MapFrom(src => src.JobVacancy.Id))

                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))


                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))

                     //.ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr))
                     //.ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.RequestStatus.StatusCode))
                     .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.RequestStatus.Id))
                       .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.RequestStatus.StatusCode))
                        .ForMember(dest => dest.StatusEn, opt => opt.MapFrom(src => src.RequestStatus.NameEn))
                         .ForMember(dest => dest.StatusAr, opt => opt.MapFrom(src => src.RequestStatus.NameAr))
                     ;

            CreateMap<JobApplication, ExcelNumOfAppPerCurrentLocationResponse>()



                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))

                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))

                     .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr));

            #endregion

            #region TotalNumberOfApplicationPerFutureSector

            CreateMap<JobApplication, GetFilterNumOfAppPerFutureSectorResponse>()

                     .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))
                     .ForMember(dest => dest.VacancyId, opt => opt.MapFrom(src => src.JobVacancy.Id))

                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))


                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))

                     //.ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr))
                     
                     .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.RequestStatus.StatusCode))
                     .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.RequestStatus.Id))
                     .ForMember(dest => dest.StatusEn, opt => opt.MapFrom(src => src.RequestStatus.NameEn))
                     .ForMember(dest => dest.StatusAr, opt => opt.MapFrom(src => src.RequestStatus.NameAr));



            CreateMap<JobApplication, ExcelNumOfAppPerFutureSectorResponse>()



                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))

                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))

                     .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr));

            #endregion

            #region TotalNumberOfApplicationPerFutureLocation

            CreateMap<JobApplication, GetFilterNumOfAppPerFutureLocationResponse>()

                     .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))
                     .ForMember(dest => dest.VacancyId, opt => opt.MapFrom(src => src.JobVacancy.Id))

                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))


                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))

                      //.ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr))
                      //.ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.RequestStatus.StatusCode))
                      .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.RequestStatus.Id))
                       .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.RequestStatus.StatusCode))
                        .ForMember(dest => dest.StatusEn, opt => opt.MapFrom(src => src.RequestStatus.NameEn))
                         .ForMember(dest => dest.StatusAr, opt => opt.MapFrom(src => src.RequestStatus.NameAr))
                     ;

            CreateMap<JobApplication, ExcelNumOfAppPerFutureLocationResponse>()



                     .ForMember(dest => dest.JobTitleAR, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleAR))
                     .ForMember(dest => dest.JobTitleEN, opt => opt.MapFrom(src => src.JobVacancy.Code + "-" + src.JobVacancy.JobTitleEN))

                     .ForMember(dest => dest.SectorAR, opt => opt.MapFrom(src => src.JobVacancy.SectorAR))
                     .ForMember(dest => dest.SectorEN, opt => opt.MapFrom(src => src.JobVacancy.SectorEN))

                     .ForMember(dest => dest.LocationAR, opt => opt.MapFrom(src => src.JobVacancy.LocationAR))
                     .ForMember(dest => dest.LocationEN, opt => opt.MapFrom(src => src.JobVacancy.LocationEN))

                      .ForMember(dest => dest.EmployeeNameAr, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameAr))
                     .ForMember(dest => dest.EmployeeNameEn, opt => opt.MapFrom(src => src.EmployeeCode + "-" + src.EmployeeNameEn))

                     .ForMember(dest => dest.CurrentEmployeeLocationAr, opt => opt.MapFrom(src => src.EmployeeProfile.LocationAr))
                     .ForMember(dest => dest.CurrentEmployeeLocationEn, opt => opt.MapFrom(src => src.EmployeeProfile.LocationEn))

                     .ForMember(dest => dest.CurrentEmployeeSectorAr, opt => opt.MapFrom(src => src.EmployeeProfile.SectorAR))
                     .ForMember(dest => dest.CurrentEmployeeSectorEn, opt => opt.MapFrom(src => src.EmployeeProfile.SectorEN))

                     .ForMember(dest => dest.JobApplicationCreatedDate, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CreatedDate.Value.ToString("dd MMM yyyy", null) : src.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))))

                     .ForMember(dest => dest.RequestStatus, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestStatus.NameEn : src.RequestStatus.NameAr));

            #endregion
        }

    }
}
