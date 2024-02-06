using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Newtonsoft.Json;
using SelfService.Domain.DTO;
using SelfService.Entities.Entities;
using SelfService.Services.Services.RequestServices.Dto;
using SelfService.Services.Services.RequestServices.validators.Dto;
using SelfService.Services.Services.SeizureService.Dto;
using Youxel.Dtos;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapSeizurey()
        {
            CreateMap<SeizureRequestDto, SeizureRequest>()
                    .ForMember(dest => dest.MainViolationType, opt => opt.MapFrom(src => src.MainViolationType.key))
                    .ForMember(dest => dest.SecondaryViolationType, opt => opt.MapFrom(src => src.SecondaryViolationType.key))
                    .ForMember(dest => dest.SeizureCategory, opt => opt.MapFrom(src => src.SeizureCategory.key))
                    .ForMember(dest => dest.MainViolationType, opt => opt.MapFrom(src => src.MainViolationType.text))
                    .ForMember(dest => dest.SecondaryViolationType, opt => opt.MapFrom(src => src.SecondaryViolationType.text))
                    .ForMember(dest => dest.SeizureCategory, opt => opt.MapFrom(src => src.SeizureCategory.key))
                    .ForMember(dest => dest.SeizureCategoryText, opt => opt.MapFrom(src => src.SeizureCategory.text))
                    .ForMember(dest => dest.ContainProhibitedItems, opt => opt.MapFrom(src => src.ContainProhibitedItems.text))
                    .ForMember(dest => dest.SellingInvoice, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.SellingInvoice.value)))
                    .ForMember(dest => dest.SeizureRecordAttachments, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.SeizureRecordAttachments.value)))
                    .ForMember(dest => dest.SadadConfirmationAttachment, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.SadadConfirmationAttachment.value)))
                    .ForMember(dest => dest.ExternalOfficerInformation, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ExternalOfficerInformation.value)))
                    .ForMember(dest => dest.PositiveForensicChemicalReport, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.PositiveForensicChemicalReport.value))) 
                .ReverseMap();
            
            CreateMap<SeizureRequest, SiezurePagedDto>()
                    .ForMember(dest => dest.MainViolationType, opt => opt.MapFrom(src => src.MainViolationTypeText))
                    .ForMember(dest => dest.SecondaryViolationType, opt => opt.MapFrom(src => src.SecondaryViolationTypeText))
                    .ForMember(dest => dest.SeizureCategory, opt => opt.MapFrom(src => src.SeizureCategoryText))
                    .ForMember(dest => dest.SellingInvoice, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<AttachmentDto>>(src.SellingInvoice)))
                    .ForMember(dest => dest.SeizureRecordAttachments, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<AttachmentDto>>(src.SeizureRecordAttachments)))
                    .ForMember(dest => dest.SadadConfirmationAttachment, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<AttachmentDto>>(src.SadadConfirmationAttachment)))
                    .ForMember(dest => dest.ExternalOfficerInformation, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<AttachmentDto>>(src.ExternalOfficerInformation)))
                    .ForMember(dest => dest.PositiveForensicChemicalReport, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<AttachmentDto>>(src.PositiveForensicChemicalReport))) 
                .ReverseMap();


            CreateMap<SeizureCategory, SeizureCategoryDto>()
                .ForMember(dest => dest.SeizureMainCategory, opt => opt.MapFrom(src => src.SeizureMainCategoryText))
                .ForMember(dest => dest.SeizureSubCategory, opt => opt.MapFrom(src => src.SeizureSubCategoryText))
                .ReverseMap();

            CreateMap<OutsideOfficer, OutsideOfficerDto>()
                .ReverseMap();
            
            CreateMap<InsideOfficer, InsideOfficerDto>()
                .ForMember(dest => dest.RoleInSeizure, opt => opt.MapFrom(src => src.RoleInSeizureText))
                .ReverseMap();

            CreateMap<SeizureCategoryTable, SeizureCategory>()
                    .ForMember(dest => dest.SeizureMainCategory, opt => opt.MapFrom(src => src.SeizureMainCategory.key))
                    .ForMember(dest => dest.SeizureMainCategoryText, opt => opt.MapFrom(src => src.SeizureMainCategory.text))
                    .ForMember(dest => dest.SeizureSubCategory, opt => opt.MapFrom(src => src.SeizureSubCategory.key))
                    .ForMember(dest => dest.SeizureSubCategoryText, opt => opt.MapFrom(src => src.SeizureSubCategory.text))
                    .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => src.Unit.key))
                .ReverseMap();
            
            CreateMap<OutsideOfficerTable, OutsideOfficer>()
                   .ForMember(dest => dest.PlaceOfWork, opt => opt.MapFrom(src => src.PlaceOfWork.text))
                .ReverseMap();
            
            CreateMap<InsideOfficerTable, InsideOfficer>()
                    .ForMember(dest => dest.RoleInSeizure, opt => opt.MapFrom(src => src.RoleInSeizure.key))
                    .ForMember(dest => dest.RoleInSeizureText, opt => opt.MapFrom(src => src.RoleInSeizure.text))
                .ReverseMap();

        } 
    }
}
