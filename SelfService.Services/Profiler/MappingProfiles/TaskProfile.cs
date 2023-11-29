using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.BpmRepository.Dtos.DelegateTask;
using SelfService.Services.Common.Dtos;
using SelfService.Services.Services.TasksService.Dto;
using SelfService.Services.Services.TasksService.Dto.Bpm;
using Youxel.Dtos;
using Youxel.Helpers.Regex;
using TaskDto = SelfService.Services.Services.TasksService.Dto.TaskDto;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapTask()
        {
            CreateMap<BpmAddTaskDto, TaskDto>()
                .ForMember(dest => dest.IsTaskDataAvailableNextTasks, opt => opt.MapFrom(src => src.IsTaskDataAvailableNextTasks != "FALSE" || string.IsNullOrEmpty(src.IsTaskDataAvailableNextTasks)))
                .ForMember(dest => dest.IsQuickAction, opt => opt.MapFrom(src => src.QuickAction != "FALSE" || string.IsNullOrEmpty(src.QuickAction)))
                .ForMember(dest => dest.ActionMobileVisibility, opt => opt.MapFrom(src => src.ActionMobileVisibility != "FALSE" || string.IsNullOrEmpty(src.ActionMobileVisibility)))
                .ForMember(dest => dest.BpmTaskId, opt => opt.MapFrom(src => src.TaskId))
                //.ForMember(dest => dest.RequestId, opt => opt.MapFrom(src => Guid.Empty.ToString())
                .ForMember(dest => dest.Actions, opt => opt.MapFrom(src => new List<Guid>().Select(x => Guid.Empty)))

                .ReverseMap();
            CreateMap<TaskPagedQueryList, TaskPagedList>().ReverseMap();

            CreateMap<TaskDto, Task>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
                .ForMember(dest => dest.BpmTaskId, opt => opt.MapFrom(src => Guid.NewGuid()))
                .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment))
                .ForMember(dest => dest.IsCompleted, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.IsQuickAction, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.IsTaskDataAvailableNextTasks, opt => opt.MapFrom(src => src.IsTaskDataAvailableNextTasks))
                .ForMember(dest => dest.TaskOnUserDepartmentNameAr, opt => opt.MapFrom(src => src.CompletedBy))
                .ForMember(dest => dest.TaskOnUserDepartmentNameEn, opt => opt.MapFrom(src => src.CompletedBy))
                .ForMember(dest => dest.TaskOnUserJobTitleAr, opt => opt.MapFrom(src => src.CompletedBy))
                .ForMember(dest => dest.TaskOnUserJobTitleEn, opt => opt.MapFrom(src => src.CompletedBy))
                .ForMember(dest => dest.TaskOnUserEmail, opt => opt.MapFrom(src => src.CompletedBy))
                .ForMember(dest => dest.TaskOnUserId, opt => opt.MapFrom(src => Regex.GetUserId(src.CompletedBy)))
                .ForMember(dest => dest.TaskOnUserNameAr, opt => opt.MapFrom(src => src.CompletedBy))
                .ForMember(dest => dest.TaskOnUserNameEn, opt => opt.MapFrom(src => src.CompletedBy))
                .ForMember(dest => dest.IsCompletedByUser, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(src => Guid.NewGuid()))
                .ForMember(dest => dest.TakenActionId, opt => opt.MapFrom(src => src.TakenActionId))
                .ReverseMap();

            CreateMap<Task, TaskPagedList>()
                .ForPath(dest => dest.Platform, opt => opt.MapFrom(src => src.Request.Platform))
                .ForPath(dest => dest.ActionCode, opt => opt.MapFrom(src => src.TakenAction.ActionCode))
                .ForPath(dest => dest.ItRequestId, opt => opt.MapFrom(src => src.Request.ItRequestId))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BpmTaskId))
                .ForPath(dest => dest.RequestId, opt => opt.MapFrom(src => src.Request.RequestOrder))
                .ForPath(dest => dest.RequestPendingOn, opt => opt.MapFrom(src => src.Request.RequestPendingOn))
                .ForPath(dest => dest.DaysRequested, opt =>
                   opt.MapFrom(src => (DateTime.Now - src.Request.CreatedDate).TotalDays))
                .ForPath(dest => dest.ServiceName,
                    opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Request.Service.NameEn : src.Request.Service.NameAr))
                .ForPath(dest => dest.Employee.Name,
                    opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Request.CreatedByNameEn : src.Request.CreatedByNameAr))
                .ForMember(dest => dest.CreatedDate, opt =>
                    opt.MapFrom(src => src.Request.CreatedDate))
                .ForPath(dest => dest.ServiceName,
                    opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Request.Service.NameEn : src.Request.Service.NameAr))
                .ForPath(dest => dest.Employee.Name,
                    opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Request.CreatedByNameEn : src.Request.CreatedByNameAr))
                .ForPath(dest => dest.Employee.Domain,
                    opt => opt.MapFrom(src => src.Request.CreatedByEmpDomain))
                .ForPath(dest => dest.Employee.Email,
                    opt => opt.MapFrom(src => src.Request.CreatedByEmail))
                .ForPath(dest => dest.Employee.PersonId,
                    opt => opt.MapFrom(src => src.Request.CreatedByPersonId))
                .ForPath(dest => dest.Employee.Position,
                    opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Request.CreatedByJobTitleEn : src.Request.CreatedByJobTitleAr))

                .ForPath(dest => dest.Status.Id,
                    opt => opt.MapFrom(src => src.Request.Status.Id))
                .ForPath(dest => dest.Status.Name,
                            opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Request.Status.NameEn : src.Request.Status.NameAr))
                .ForPath(dest => dest.Status.StatusCode,
                    opt => opt.MapFrom(src => src.Request.Status.StatusCode))
                .ForPath(dest => dest.Status.StatusColor,
                    opt => opt.MapFrom(src => src.Request.Status.StatusColor))
                .ForPath(dest => dest.BusinessServiceName, opt => opt.MapFrom(src => src.Request.Service.BusinessServiceName))
                .ReverseMap();

            CreateMap<Task, TaskDetailDto>()
                .ForPath(dest => dest.IsReopenAllowed, opt => opt.MapFrom(src => src.Request.IsReopenAllowed))
                .ForPath(dest => dest.ItRequestId, opt => opt.MapFrom(src => src.Request.ItRequestId))
                .ForPath(dest => dest.TaskOnUserDepartmentName,
                    opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.RequestPendingOn.NameEn: src.RequestPendingOn.NameAr))
                .ForPath(dest => dest.TaskOnUserJobTitle,
                            opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? 
                            !string.IsNullOrEmpty(src.TaskOnUserJobTitleEn) ? src.TaskOnUserJobTitleEn : src.TaskOnUserJobTitleAr :
                             string.IsNullOrEmpty(src.TaskOnUserJobTitleAr) ? src.TaskOnUserJobTitleEn : src.TaskOnUserJobTitleAr))
               
                .ForPath(dest => dest.TaskOnUserName,
                                    opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.TaskOnUserNameEn : src.TaskOnUserNameAr))
                .ReverseMap();
             CreateMap<Task,  LogReportDto>()
                .ForPath(dest => dest.TaskOnUserDepartmentName,
                    opt => opt.MapFrom(src =>  src.RequestPendingOn.NameEn ))
                .ForPath(dest => dest.TaskOnUserJobTitle,
                            opt => opt.MapFrom(src =>   !string.IsNullOrEmpty(src.TaskOnUserJobTitleEn) ?
                            src.TaskOnUserJobTitleEn : src.TaskOnUserJobTitleAr  ))
               
                .ForPath(dest => dest.TaskOnUserName,
                                    opt => opt.MapFrom(src => src.TaskOnUserNameEn ))
                 .ForPath(dest => dest.RequestId,opt => opt.MapFrom(src =>src.Request.RequestOrder))
                 .ForPath(dest => dest.RequesterName,opt => opt.MapFrom(src =>src.Request.CreatedByNameEn))
                 .ForPath(dest => dest.NationalId,opt => opt.MapFrom(src =>src.TaskOnUserEmpId))
                 .ForPath(dest => dest.TaskOnEmployeeName,opt => opt.MapFrom(src =>  src.TaskOnUserNameEn  ))
                 .ForPath(dest => dest.RequestStatusAr,opt => opt.MapFrom(src =>  src.Request.Status.NameAr  ))
                 .ForPath(dest => dest.RequestStatusEn,opt => opt.MapFrom(src =>  src.Request.Status.NameEn  ))
                 //.ForPath(dest => dest.ti, opt => opt.Ignore())
                 //.ForPath(dest => dest.LocalTime, opt => opt.Ignore())
                 .ReverseMap();
            
             CreateMap<Task, LogReportArDto>()
                .ForPath(dest => dest.TaskOnUserDepartmentName,
                    opt => opt.MapFrom(src =>    src.RequestPendingOn.NameAr))
                .ForPath(dest => dest.TaskOnUserJobTitle,
                            opt => opt.MapFrom(src =>  
                             string.IsNullOrEmpty(src.TaskOnUserJobTitleAr) ? src.TaskOnUserJobTitleEn : src.TaskOnUserJobTitleAr))
               
                .ForPath(dest => dest.TaskOnUserName,
                                    opt => opt.MapFrom(src =>   src.TaskOnUserNameAr))
                 .ForPath(dest => dest.RequestId,opt => opt.MapFrom(src =>src.Request.RequestOrder))
                 .ForPath(dest => dest.RequesterName, opt => opt.MapFrom(src => src.Request.CreatedByNameAr))
                 .ForPath(dest => dest.NationalId,opt => opt.MapFrom(src =>src.TaskOnUserEmpId))
                 .ForPath(dest => dest.TaskOnEmployeeName,opt => opt.MapFrom(src =>   src.TaskOnUserNameAr))
                 .ForPath(dest => dest.RequestStatusAr, opt => opt.MapFrom(src => src.Request.Status.NameAr))
                 .ForPath(dest => dest.RequestStatusEn, opt => opt.MapFrom(src => src.Request.Status.NameEn))
                 .ReverseMap();

            CreateMap<DelegateTaskDto, DelegateTaskBody>()
                .ReverseMap();

            CreateMap<Task, UserTasksPagedList>()
               .ForPath(dest => dest.ItRequestId, opt => opt.MapFrom(src => src.Request.ItRequestId))
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BpmTaskId))
               .ForPath(dest => dest.RequestId, opt => opt.MapFrom(src => src.Request.RequestOrder))
               .ForPath(dest => dest.RequestPendingOn, opt => opt.MapFrom(src => src.Request.RequestPendingOn))
               .ForPath(dest => dest.DaysRequested, opt =>
                  opt.MapFrom(src => (DateTime.Now - src.Request.CreatedDate).TotalDays))
               .ForPath(dest => dest.ServiceName,
                   opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Request.Service.NameEn : src.Request.Service.NameAr))
               .ForPath(dest => dest.Employee.Name,
                   opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Request.CreatedByNameEn : src.Request.CreatedByNameAr))
               .ForMember(dest => dest.CreatedDate, opt =>
                   opt.MapFrom(src => src.Request.CreatedDate))
               .ForPath(dest => dest.ServiceName,
                   opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Request.Service.NameEn : src.Request.Service.NameAr))
               .ForPath(dest => dest.Employee.Name,
                   opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Request.CreatedByNameEn : src.Request.CreatedByNameAr))
               .ForPath(dest => dest.Employee.Domain,
                   opt => opt.MapFrom(src => src.Request.CreatedByEmpDomain))
               .ForPath(dest => dest.Employee.Email,
                   opt => opt.MapFrom(src => src.Request.CreatedByEmail))
               .ForPath(dest => dest.Employee.PersonId,
                   opt => opt.MapFrom(src => src.Request.CreatedByPersonId))
               .ForPath(dest => dest.Employee.Position,
                   opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Request.CreatedByJobTitleEn : src.Request.CreatedByJobTitleAr))
               .ForPath(dest => dest.Status.Id,
                   opt => opt.MapFrom(src => src.Request.Status.Id))
               .ForPath(dest => dest.Status.Name,
                           opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.Request.Status.NameEn : src.Request.Status.NameAr))
               .ForPath(dest => dest.Status.StatusCode,
                   opt => opt.MapFrom(src => src.Request.Status.StatusCode))
               .ForPath(dest => dest.Status.StatusColor,
                   opt => opt.MapFrom(src => src.Request.Status.StatusColor))
               .ForPath(dest => dest.BusinessServiceName, opt => opt.MapFrom(src => src.Request.Service.BusinessServiceName))
               .ReverseMap();

        }
    }
}
