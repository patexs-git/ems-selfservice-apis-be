using System;
using System.Threading;
using SelfService.Entities.Entities;
using SelfService.Services.Services.RequestCommentsService.Dto;
using SelfService.Services.Services.RequestCommentsService.Dto.Bpm;
using Youxel.Dtos;
using Youxel.Helpers.Regex;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapRequestComment()
        {
            CreateMap<RequestComment, RequestCommentDto>()
                .ForPath(dest => dest.Employee.Name,
                    opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CommentedByNameEn : src.CommentedByNameAr))
                .ForPath(dest => dest.Employee.Department,
                    opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CommentedByDepartmentNameEn : src.CommentedByDepartmentNameAr))
                .ForPath(dest => dest.Employee.Position,
                    opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.CommentedByJobTitleEn : src.CommentedByJobTitleAr))
                .ForPath(dest => dest.Employee.Email,
                    opt => opt.MapFrom(src => src.CommentedByEmail))
                .ForPath(dest => dest.Employee.PersonId,
                    opt => opt.MapFrom(src => src.CommentedByPersonId))
                .ForPath(dest => dest.Employee.Domain,
                    opt => opt.MapFrom(src => src.CommentedByEmployeeDomain))
                .ForPath(dest => dest.DaysRequested, opt =>
                    opt.MapFrom(src => (DateTime.Now - src.CreatedDate).Value.TotalDays))
                .ReverseMap();
            CreateMap<AddRequestCommentWithEmployeeDto, RequestComment>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForPath(dest => dest.CreatedById, opt => opt.MapFrom(src => Regex.GetUserId(src.Employee.CreatedByEmail)))
                .ForPath(dest => dest.CommentedByNameEn, opt => opt.MapFrom(src => src.Employee.CreatedByNameEn))
                .ForPath(dest => dest.CommentedByNameAr, opt => opt.MapFrom(src => src.Employee.CreatedByNameAr))
                .ForPath(dest => dest.CommentedByDepartmentNameEn, opt => opt.MapFrom(src => src.Employee.CreatedByDepartmentNameEn))
                .ForPath(dest => dest.CommentedByEmployeeDomain,
                    opt => opt.MapFrom(src => src.Employee.CreatedByEmpDomain))
                .ForPath(dest => dest.CommentedByDepartmentNameAr, opt => opt.MapFrom(src => src.Employee.CreatedByDepartmentNameAr))
                .ForPath(dest => dest.CommentedByJobTitleEn, opt => opt.MapFrom(src => src.Employee.CreatedByJobTitleEn))
                .ForPath(dest => dest.CommentedByJobTitleAr, opt => opt.MapFrom(src => src.Employee.CreatedByJobTitleAr))
                .ForPath(dest => dest.CommentedByEmployeeNumber, opt => opt.MapFrom(src => src.Employee.CreatedByEmployeeNumber))
                .ForPath(dest => dest.CommentedByEmail, opt => opt.MapFrom(src => src.Employee.CreatedByEmail))
                .ForPath(dest => dest.CommentedByEmpId, opt => opt.MapFrom(src => src.Employee.CreatedByEmpId))
                .ForPath(dest => dest.CommentedByPersonId, opt => opt.MapFrom(src => src.Employee.CreatedByPersonId))
                .ReverseMap();

            CreateMap<AddRequestCommentAttachmentDto, RequestCommentAttachment>()
                .ReverseMap();
            CreateMap<AddBpmRequestCommentAttachmentDto, RequestCommentAttachment>()
                .ReverseMap();

            CreateMap<RequestCommentAttachment, RequestCommentAttachmentDto>()
                .ReverseMap();


        }
    }
}
