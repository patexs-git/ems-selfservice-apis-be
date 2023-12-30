using AutoMapper;
using Newtonsoft.Json;
using RestSharp.Serialization.Json;
using SelfService.Domain.DTO;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SelfService.Services.Services.RequestServices.Dto.RequestModel
{
    public class RequestMapperProfile : Profile
    {
        string format = "dd/MM/yyyy";

        public RequestMapperProfile()
        {
            CreateMap<InitiateRequestDtoRoot, BuildingAccessCardRequestForm>()
                .ForMember(dest => dest.accessType, opt => opt.MapFrom(src => GetString(src.Payload.ToList(), "accessType")))
                .ForMember(dest => dest.requestType, opt => opt.MapFrom(src => GetString(src.Payload.ToList(), "requestType")))
                .ForMember(dest => dest.attachments, opt => opt.MapFrom(src => GetAttachmentsListValue(src.Payload.ToList(), "attachments")))
                .ForMember(dest => dest.cardExpiryDateContractor, opt => opt.MapFrom(src => GetDatePicker(src.Payload.ToList(), "cardExpiryDateContractor")))
                .ForMember(dest => dest.dateRangeTrainee, opt => opt.MapFrom(src => DateRangePicker(src.Payload.ToList(), "dateRangeTrainee"))).ReverseMap();
        }


        private List<AttachedDto> GetAttachmentsListValue(List<InitiateRequestDto> item, string propertyName)
        {
            var output = item.FirstOrDefault(e => e.name == propertyName);
            var fileList = new List<AttachedDto>();
            foreach (var fileItem in output.value)
            {
                var f = JsonConvert.SerializeObject(fileItem);
                var file= JsonConvert.DeserializeObject<AttachedDto>(f);
                fileList.Add(file);
            }
            //var file = Map<AttachmentDto>(output.value);
            return fileList;
        }
        private int GetIntValue(List<InitiateRequestDto> item, string propertyName)
        {
            var output = item.FirstOrDefault(e => e.name == propertyName);
            string stringValue = (string)(output.value?.FirstOrDefault());
            return string.IsNullOrEmpty(stringValue) ? 0 : int.Parse(stringValue);
        }

        private string GetString(List<InitiateRequestDto> item, string propertyName)
        {
            var output = item.FirstOrDefault(e => e.name == propertyName);
            return (string)(output.value?.FirstOrDefault()).text;
        }
        private List<object> GetListValue(List<InitiateRequestDto> item, string propertyName)
        {
            var output = item.FirstOrDefault(e => e.name == propertyName);
            var list = output.value.ToList();
            return list;
        }

        private DateTime? GetDatePicker(List<InitiateRequestDto> item, string propertyName)
        {
            var output = item.FirstOrDefault(e => e.name == propertyName);
            if(output.value?.FirstOrDefault() != null)
            {
                var dateValue = DateTime.ParseExact(output.value?.FirstOrDefault(), format, null);
                return dateValue;
            }
            return null;
        }
        private List<DateTime> DateRangePicker(List<InitiateRequestDto> item, string propertyName)
        {
            var output = item.FirstOrDefault(e => e.name == propertyName);
            var dates = new List<DateTime>();
            
            foreach(var date in output.value)
            {
                try
                {
                    var dateValue = DateTime.ParseExact(date, format, null);
                    dates.Add(dateValue);
                }catch(Exception ex) { }
            }
            return dates;
        }
    }
}
