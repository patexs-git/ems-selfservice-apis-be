using Microsoft.Extensions.Configuration;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Repositories.TemplateRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.DependencyInjection;
using Youxel.Dtos;
using Youxel.Helpers.HttpClientHelper.InternalHelper;

namespace SelfService.Integration.Repositories.TemplateRepository
{
    public interface ITemplateRepository :ITransientDependency
    {
      
        Task<string> GetTemplateAsString(TemplateGenerateDto templateGenerateDto, Language language);
    Task<string> GetTemplateAsBase64(TemplateGenerateDto templateGenerateDto, Language languageCode);
    Task<string> GenerateHtmlAsPdfBase64(htmlDto dto, Language languageCode);

}
}