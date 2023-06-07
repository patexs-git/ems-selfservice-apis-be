using SelfService.Entities.Entities;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesPostedService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapAppsInCurrentManagerApprovalStgProfile()
        {

            CreateMap<JobApplication, GetFilterAppsInCurrentManagerRequest>()
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.JobVacancy.JobTitleCode))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.JobVacancy.LocationCode))
                .ForMember(dest => dest.DateOfApplicationFrom, opt => opt.MapFrom(src => src.CreatedDate))
                .ForMember(dest => dest.DateOfApplicationTo, opt => opt.MapFrom(src => src.CreatedDate))
                .ForMember(dest => dest.Sector, opt => opt.MapFrom(src => src.SectorId))
                .ForMember(dest => dest.ManagerName, opt => opt.MapFrom(src => src.ManagerNameEn))
                .ForMember(dest => dest.ManagerName, opt => opt.MapFrom(src => src.ManagerNameAr))
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.EmployeeNameEn))
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.EmployeeNameAr))
                .ForMember(dest => dest.SLAStatus, opt => opt.MapFrom(src => src.SlaStatusId))
                .ReverseMap();

            CreateMap<JobApplication, ExcelReportAppsInCurrentManagerRequest>()
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.JobVacancy.JobTitleCode))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.JobVacancy.LocationCode))
                .ForMember(dest => dest.DateOfApplicationFrom, opt => opt.MapFrom(src => src.CreatedDate))
                .ForMember(dest => dest.DateOfApplicationTo, opt => opt.MapFrom(src => src.CreatedDate))
                .ReverseMap();
        }
    }
}
