using System;
using System.Text;
using Youxel.Configurations;
using Youxel.Dtos;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Serilog.Context;

namespace Youxel
{
    public static class SharedMethods
    {


        public static string GetFileContent(string filePath)
        {
            return System.IO.File.ReadAllText(filePath, Encoding.UTF8);

        }
        public static string AttachmentSize(decimal size)
        {
            if (size < 1)
            {
                var sizeInKB = Math.Round(size * 1000);
                return String.Concat(sizeInKB, "KB");
            }
            else
            {
                return String.Concat(Math.Round(size), "MB");
            }


        }
        public static string ThumbnailType(string extension)
        {
            if (extension.ToLower() == "png" || extension.ToLower() == "jpg" || extension.ToLower() == "bmp" || extension.ToLower() == "jpeg" || extension.ToLower() == "gif" || extension.ToLower() == "tiff" || extension.ToLower() == "svg")
            {
                return "Image";
            }

            if (extension.ToLower() == "pdf" || extension.ToLower() == "csv")
            {
                return "File";
            }
            return "Video";
        }

        public static string GetAttachmentType(string extension)
        {
            var type = extension.ToLower() == "png" ||
                       extension.ToLower() == "jpg" ||
                       extension.ToLower() == "bmp" ||
                       extension.ToLower() == "jpeg" ||
                       extension.ToLower() == "gif" ||
                       extension.ToLower() == "tiff" ||
                       extension.ToLower() == "svg"
                ? "Image"
                : "File";
            return type;
        }

        public static Guid GetRequestActivityType(RequestActivityType activityType)
        {
            Guid activityTypeId;
            IConfigurationRoot root = AppSettingsConfigurations.ReadConfigurationFromAppSettings();
            var requestActivitiesIDs = root.GetSection("RequestActivitiesIDs");
            string submitRequest = requestActivitiesIDs["SubmitRequest"];
            string comment = requestActivitiesIDs["Comment"];
            string changeStatus = requestActivitiesIDs["ChangeStatus"];
            string takeAction = requestActivitiesIDs["TakeAction"];
            string uploadAttachment = requestActivitiesIDs["UploadAttachment"];
            switch (activityType)
            {
                case RequestActivityType.SubmitRequest:
                    activityTypeId = Guid.Parse(submitRequest);
                    break;
                case RequestActivityType.Comment:
                    activityTypeId = Guid.Parse(comment);
                    break;
                case RequestActivityType.ChangeStatus:
                    activityTypeId = Guid.Parse(changeStatus);
                    break;
                case RequestActivityType.TakeAction:
                    activityTypeId = Guid.Parse(takeAction);
                    break;
                case RequestActivityType.UploadAttachment:
                    activityTypeId = Guid.Parse(uploadAttachment);
                    break;
                default:
                    activityTypeId = Guid.Parse(uploadAttachment);
                    break;

            }

            return activityTypeId;
        }
        public static void SetUserIdLogError(string UserId)
        {

            if (!string.IsNullOrEmpty(UserId))
            {
                LogContext.PushProperty("UserEmail", UserId);
            }

        }

        public static string SerializeObjectException(Exception e , string url)
        {

            var serializerSettings = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                Formatting = Formatting.Indented
            };
            var exception = new
            {
                e.Message,
                e.StackTrace,
                e.InnerException,
                url
            };

            string exceptionJson = JsonConvert.SerializeObject(exception, serializerSettings);
            return exceptionJson;
        }
        

    }
}
