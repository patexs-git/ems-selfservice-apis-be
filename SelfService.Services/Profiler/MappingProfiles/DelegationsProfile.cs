using System;
using System.Threading;
using SelfService.Entities.Entities;
using SelfService.Services.Services.DelegationsService.Dto;
using Youxel.Dtos;
using Youxel.Helpers.Regex;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        private const string ManualKeyword = "manual";
        private const string LeavesKeyword = "leaves";
        public void MapDelegations()
        {
            CreateMap<AddDelegationDto,Delegations>()
                .ForPath(dest => dest.DelegateFromUserName, opt => opt.MapFrom(src =>Regex.GetUserId(src.DelegateFrom)))
                .ForPath(dest => dest.DelegateToUserName, opt => opt.MapFrom(src => Regex.GetUserId(src.DelegateTo)))
                .ReverseMap();

            Func<Delegations, string> mapDelegationType = (source) =>
            {
                if (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName.ToLower() == Language.En.ToString().ToLower())
                    return source.DelegateType;
                //https://youxelteam.visualstudio.com/Project_GAZT/_workitems/edit/75655
                return source.DelegateType.ToLower() switch
                {
                    ManualKeyword => "يدوي",
                    LeavesKeyword => "الإجازات",
                    _ => null
                };
            };

            CreateMap<Delegations, DelegationDto>()
                .ForPath(dest => dest.LeaveTypeName, opt => opt.MapFrom(src => Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? src.LeaveTypeNameEn : src.LeaveTypeNameAr))
                .ForPath(dest=>dest.DelegateType,opt=>opt.MapFrom(src=>mapDelegationType(src)))
                .ForPath(dest=>dest.IsEditable,opt=>opt.MapFrom(src=>src.DelegateType.ToLower()==ManualKeyword))
                .ReverseMap();

            

        }

        
    }
}