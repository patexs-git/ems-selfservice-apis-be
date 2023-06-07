using System;
using SelfService.Domain.DTO;
using SelfService.Entities.Entities;
using SelfService.Services.Services.RequestServices.Dto;
using Youxel.Helpers.Regex;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapRequestAttachment()
        {
            CreateMap<RequestAttachment, RequestAttachmentDto>()
                .ReverseMap();

            CreateMap<AddRequestAttachmentDto, RequestAttachment>()
                .ReverseMap();

            CreateMap<AddRequestAttachmentDto, AddRequestAttachmentWithEmployeeDto>()
                .ReverseMap();

            CreateMap<AddRequestAttachmentWithEmployeeDto, RequestAttachment>()
                .ForPath(dest => dest.UploadedByNameEn, opt => opt.MapFrom(src => src.Employee.CreatedByNameEn))
                .ForPath(dest => dest.UploadedByNameAr, opt => opt.MapFrom(src => src.Employee.CreatedByNameAr))
                .ForPath(dest => dest.UploadedByDepartmentNameEn, opt => opt.MapFrom(src => src.Employee.CreatedByDepartmentNameEn))
                .ForPath(dest => dest.UploadedByDepartmentNameAr, opt => opt.MapFrom(src => src.Employee.CreatedByDepartmentNameAr))
                .ForPath(dest => dest.UploadedByJobTitleEn, opt => opt.MapFrom(src => src.Employee.CreatedByJobTitleEn))
                .ForPath(dest => dest.UploadedByJobTitleAr, opt => opt.MapFrom(src => src.Employee.CreatedByJobTitleAr))
                .ForPath(dest => dest.UploadedByEmpId, opt => opt.MapFrom(src => src.Employee.CreatedByEmployeeNumber))
                .ForPath(dest => dest.UploadedByEmail, opt => opt.MapFrom(src => src.Employee.CreatedByEmail))
                .ForPath(dest => dest.UploadedByEmpId, opt => opt.MapFrom(src => src.Employee.CreatedByEmpId))
                .ForPath(dest => dest.UploadedByPersonId, opt => opt.MapFrom(src => src.Employee.CreatedByPersonId))
                .ReverseMap();
        
        }
    }
}
