using SelfService.Domain.DTO;
using SelfService.Services.Services.RequestServices.validators.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators
{
    public class ValidationGenerator
    {
        public static void FillObject<T>(T obj, InitiateRequestDto[] payload)
        {
            var properties = typeof(T).GetProperties();
            foreach (var property in properties)
            {
                var propertyName = property.Name;
                var item = payload.FirstOrDefault(e => e.name.ToLower() == propertyName.ToLower());
                if (item != null)
                {
                    var value = item.value;
                    if (property.PropertyType == typeof(List<string>))
                    {
                        List<string> finalValue = GetListItemValue(value);
                        property.SetValue(obj, finalValue);
                    }
                    else if (property.PropertyType == typeof(DropDownDto))
                    {
                        DropDownDto finalValue = GetDropDownItemValue(value);
                        property.SetValue(obj, finalValue);
                    }
                    else if (property.PropertyType == typeof(List<AttachmentDto>))
                    {
                        List<AttachmentDto> finalValue = GetAttachmentItemValue(value);
                        property.SetValue(obj, finalValue);
                    }
                }
            }
        }


        private static DropDownDto GetDropDownItemValue(List<dynamic> value)
        {
            if (value.Count != 0)
            {
                return new DropDownDto() { key = value.FirstOrDefault().key, text = value.FirstOrDefault().text };
            }
            return null;
        }
        private static List<AttachmentDto> GetAttachmentItemValue(List<dynamic> value)
        {
            var attachmentList = new List<AttachmentDto>();
            if (value.Count != 0)
            {
                foreach (dynamic item in value)
                {
                    attachmentList.Add(new AttachmentDto()
                    {
                        Url = item.url,
                        FileName = item.fileName,
                        Extension = item.extension,
                        Size = item.size,
                        FileId = item.fileId,
                        IsPublic = item.isPublic,
                    });
                }
            }
            return attachmentList;
        }

        private static List<string> GetListItemValue(List<dynamic> value)
        {
            var itemList = new List<string>();
            if (value.Count != 0)
            {
                foreach (dynamic item in value)
                {
                    itemList.Add(item);
                }
            }
            return itemList;
        }
    }
}
