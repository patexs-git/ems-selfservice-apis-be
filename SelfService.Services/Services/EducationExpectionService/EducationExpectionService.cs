using Microsoft.Extensions.Configuration; 
using SelfService.Domain.Abstraction; 
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities; 
using System; 
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models; 
namespace SelfService.Services.Services.EducationExpectionService
{
    public class EducationExpectionService : ServiceResponse, IEducationExpectionService
    {
        private readonly string _language;
        private readonly MicroServicesUrls _urls;
        private readonly IConfiguration _configuration;
        private readonly IEducationExpectionsRepository _educationExpectionsRepository;


        public EducationExpectionService(  MicroServicesUrls urls,
             IConfiguration configuration, IEducationExpectionsRepository educationExpectionsRepository
            ) 
        {
            _urls = urls;
            _configuration = configuration;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
            _educationExpectionsRepository = educationExpectionsRepository;
        }

        public   async Task<ServiceOutput> GetEducationExpectionForEmployeeId(string EmployeeId)
        {
            var query = await _educationExpectionsRepository.FirstOrDefaultAsync(x => x.EmployeeId == EmployeeId);
          
            return GetResponse(query);

            //return GetResponse(data);
        }

      }
}