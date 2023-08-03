using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SelfService.Domain.DTO.Attatchment;
using SelfService.Integration.Repositories.FileRepository.Dtos;
using Youxel.Dtos;
using TokenDto = SelfService.Integration.Repositories.FileRepository.Dtos.TokenDto;

namespace SelfService.Integration.Repositories.FileRepository
{
    public interface IFileRepository
    {
        Task<FileDto> UploadFile(string fileName, string file , string attachmentExtension, Language lang);
        Task<List<TokenDto>> GetTokens(List<Guid> ids);
        Task<dynamic> GetBase64ByFileId(Guid id);
        Task<List<Base64ResponseDto>> GetBase64ByFileIds(List<FileTokenDto> dtos);
        Task<UploadFileInFileManagerResponse> UploadFileEMS(List<IFormFile> File);
    }
}
