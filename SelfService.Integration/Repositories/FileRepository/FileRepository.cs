using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SelfService.Domain.DTO.Attatchment;
using SelfService.Domain.Enum;
using SelfService.Domain.Helpers;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Dto;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.FileRepository.Dtos;
using Youxel.Dtos;
using Youxel.Dtos.RequestAndResponse;
using TokenDto = SelfService.Integration.Repositories.FileRepository.Dtos.TokenDto;

namespace SelfService.Integration.Repositories.FileRepository
{
    public class FileRepository : IFileRepository
    {
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly MicroServicesUrls _microServicesUrls;
        private readonly IConfiguration _configuration;
        public FileRepository(IRestSharpContainer restSharpContainer, IConfiguration configuration, MicroServicesUrls microServicesUrls)
        {
            _restSharpContainer = restSharpContainer;
            _microServicesUrls = microServicesUrls;
            _configuration = configuration;
        }


        public async Task<FileDto> UploadFile(string fileName, string file , string attachmentExtension, Language lang)
        {
            var convertedFile = Convert.FromBase64String(file);
            var type = file.Substring(0, 5);
            var dto = new UploadFileDto
            {
                FileBytes = convertedFile,
                FileName = fileName,
                MimeType = FileContentType.GetFileContentType(type),
                IsPublic = false,
                StorageType = StorageType.LocalStorage,
                AttachmentExtension =  attachmentExtension
            };
            
            var result =
                await _restSharpContainer.SendRequest<GenericGlobalResponse<FileDto>>(_microServicesUrls.UploadAsBytesWithBasicAuthUrl, Method.POST, dto);
            var fileDto =result.Result.Data;
            return fileDto;
        }
        public async Task<List<TokenDto>> GetTokens(List<Guid> ids)
        {
            var result =
                await _restSharpContainer.SendRequest<JObject>(
                    _microServicesUrls.GenerateToken, Method.POST, ids);
            var data = result["result"];
            var tokens = JsonConvert.DeserializeObject<List<TokenDto>>(data.ToString());
            return tokens;
        }

        public async Task<dynamic> GetBase64ByFileId(Guid id)
        {
            var result =
                await _restSharpContainer.SendRequest<JObject>(
                    _microServicesUrls.GetImageAsBase64 + "/" + id, Method.GET);
            var data = result["result"];
            var attachment = JsonConvert.DeserializeObject<dynamic>(data.ToString());
            return attachment;
        }

        public async Task<List<Base64ResponseDto>> GetBase64ByFileIds(List<FileTokenDto> dtos)
        {
            var result =
                await _restSharpContainer.SendRequest<JObject>(
                    _microServicesUrls.GetFileListAsBase64, Method.POST , dtos);
            var data = result["result"]["data"];
            var attachment = JsonConvert.DeserializeObject<List<Base64ResponseDto>>(data.ToString());
            return attachment;
        }

        public async Task<UploadFileInFileManagerResponse> UploadFileEMS(List<IFormFile> File)
        {
            var headers = new Dictionary<string, string>()
            {
                {"Content-Type"," multipart/form-data"},
            };
            var result =
                await _restSharpContainer.SendRequestAttachFileManagerEms(_microServicesUrls.UploadFileEmsUrl, Method.POST, _configuration["BasicAuth:UserName"], _configuration["BasicAuth:Password"], File,null,headers);
            // var fileDto = result.select(result);

            return result;
        }
    }
}
