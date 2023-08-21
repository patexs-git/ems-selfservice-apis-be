
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestSharp;
using SelfService.Domain.Abstraction;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.InternalServices.TemporaryAssignmentService.Dto;
using SelfService.Services.Services.RequestServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Youxel.Dtos;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Exceptions;

namespace SelfService.Services.InternalServices.TemporaryAssignmentService
{
    public class TemporaryAssignmentInternalService : ITemporaryAssignmentInternalService
    {
        private readonly ITemporaryAssignmentConfigurationRepository temporaryAssignmentConfigurationRepository;
        private readonly IIRequestRepository requestRepository;
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly ExternalServicesUrls _externalServicesUrls;
        private readonly Language _language;
        private readonly IConfiguration _configuration;
        private readonly string _userName;
        private readonly string _password;
        private readonly ILogger _logger;
        public TemporaryAssignmentInternalService(ITemporaryAssignmentConfigurationRepository temporaryAssignmentConfigurationRepository,
            IIRequestRepository _requestRepository,
             IRestSharpContainer restSharpContainer,
             ExternalServicesUrls externalServicesUrls,
             IConfiguration configuration,
              ILogger<TemporaryAssignmentInternalService> logger
            ) 

        {
            _configuration = configuration;
            this.temporaryAssignmentConfigurationRepository = temporaryAssignmentConfigurationRepository;
            this.requestRepository = _requestRepository;
            _externalServicesUrls = externalServicesUrls;
            _restSharpContainer = restSharpContainer;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
    ? Language.En
    : Language.Ar;
                    _userName = _configuration["BpmCredentials:UserName"];
            _password = _configuration["BpmCredentials:Password"];
            _logger = logger;
        }

        public async Task<bool> CheckCountOfWorkingDays(DateTime startDate, DateTime endDate)
        {
            try
            {
                // Difference in days, hours, and minutes.
                
                TimeSpan ts = endDate - startDate;
                //TODO INTEGRAT GET
                int numberOfWorkingDays = ts.Days+1;
                var url = _externalServicesUrls.EmsBpmGetHolidays + $"/{startDate.ToString("dd-MM-yyyy")}AND{endDate.ToString("dd-MM-yyyy")}";
                var headers = new Dictionary<string, string>()
                        {
                {"languageCode",_language.ToString()},
                            {"platForm","Web"}
                        };
                var holidays = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<HolidayCalendarDto>>(url, Method.GET, _userName, _password, headers);
                //minus holidays count
                // minus weedend
                if (holidays == null)
                {
                    _logger.LogError("requester data At GET HolidayCalender" );
                    throw new YouxelException("ERR_INT_01");
                }
                if (holidays.Errors.Count == 0 && holidays.Response != null)
                {
                    numberOfWorkingDays = numberOfWorkingDays - holidays.Response.HolidayCalendars.Count();
                }
                for (var day = startDate.Date; day.Date <= endDate.Date; day = day.AddDays(1))
                {
                    if (day.DayOfWeek == DayOfWeek.Friday || day.DayOfWeek == DayOfWeek.Saturday)
                    {
                        numberOfWorkingDays--;
                    }
                }
                var res = await temporaryAssignmentConfigurationRepository.FirstOrDefaultAsync(x => x.MaxWorkDayOfTransfer > 0);
                //  int days = res.Select(x => x.MaxWorkDayOfTransfer).FirstOrDefault();
                if (res.MaxWorkDayOfTransfer >= numberOfWorkingDays)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError("requester data At GET HolidayCalender" + JsonConvert.SerializeObject(ex));
                throw new YouxelException(ex.Message);
            }

        }

        public async Task<bool> CheckOnEmpolyeeNumberOfTransfer(string empoyeeId)
        {
            var res = await temporaryAssignmentConfigurationRepository.FirstOrDefaultAsync(x=>x.MaxNumberOfTransfer>0);
            //int Maxnumberofrequest = res.Select(x => x.MaxNumberOfTransfer).FirstOrDefault(); ;
            var allrequest = await requestRepository.GetAllAsync(x=>x.CreatedForEmpId==empoyeeId&&x.CreatedDate.Year.Equals(DateTime.Now.Year)&&x.FormCode=="TemporaryAssignmentForm"&&x.StatusId== (int)Domain.Enum.Status.Completed);
            int numberOfRequest = allrequest.Count();
            if (numberOfRequest <= res.MaxNumberOfTransfer)
            {
                return true;
            }
            return false;
        }



    }
}
