
using RestSharp;
using SelfService.Domain.Abstraction;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Helpers.RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Youxel.Dtos;
using Youxel.Dtos.RequestAndResponse;

namespace SelfService.Services.InternalServices.TemporaryAssignmentService
{
    public class TemporaryAssignmentInternalService : ITemporaryAssignmentInternalService
    {
        private readonly ITemporaryAssignmentConfigurationRepository temporaryAssignmentConfigurationRepository;
        private readonly IIRequestRepository requestRepository;
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly MicroServicesUrls _microServicesUrls;
        private readonly Language _language;
        public TemporaryAssignmentInternalService(ITemporaryAssignmentConfigurationRepository temporaryAssignmentConfigurationRepository,
            IIRequestRepository _requestRepository,
             IRestSharpContainer restSharpContainer,
             MicroServicesUrls microServicesUrls
            ) 

        {
            this.temporaryAssignmentConfigurationRepository = temporaryAssignmentConfigurationRepository;
            this.requestRepository = _requestRepository;
            _microServicesUrls = microServicesUrls;
            _restSharpContainer = restSharpContainer;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
    ? Language.En
    : Language.Ar;
        }

        public async Task<bool> CheckCountOfWorkingDays(DateTime startDate, DateTime endDate)
        {
            // Difference in days, hours, and minutes.

            TimeSpan ts = endDate - startDate;
            //TODO INTEGRAT GET
            int numberOfWorkingDays = ts.Days;
            //var UsersInfo = _microServicesUrls.GetHolidays + $"?StartDate={startDate}&EndDate={endDate}";
            //var headers = new Dictionary<string, string>()
            //            {
            //    {"languageCode",_language.ToString()},
            //                {"platForm","Web"}
            //            };
            //var holidays = await _restSharpContainer.SendRequest<GenericGlobalResponse<List<object>>>(UsersInfo, Method.GET, null, null, headers);
            // minus holidays count
            // minus weedend
            for (var day = startDate.Date; day.Date <= endDate.Date; day = day.AddDays(1))
            {
                if(day.DayOfWeek==DayOfWeek.Friday|| day.DayOfWeek == DayOfWeek.Saturday)
                {
                    numberOfWorkingDays--;
                }
            }
                var res = await temporaryAssignmentConfigurationRepository.FirstOrDefaultAsync(x=>x.MaxWorkDayOfTransfer>0);
          //  int days = res.Select(x => x.MaxWorkDayOfTransfer).FirstOrDefault();
            if (res.MaxWorkDayOfTransfer >= numberOfWorkingDays)
            {
                return true;
            }
            return false;
        }

        public async Task<bool> CheckOnEmpolyeeNumberOfTransfer(string empoyeeId)
        {
            var res = await temporaryAssignmentConfigurationRepository.FirstOrDefaultAsync(x=>x.MaxNumberOfTransfer>0);
            //int Maxnumberofrequest = res.Select(x => x.MaxNumberOfTransfer).FirstOrDefault(); ;
            var allrequest = await requestRepository.GetAllAsync(x=>x.CreatedForEmpId==empoyeeId&&x.CreatedDate.Year.Equals(DateTime.Now.Year)&&x.FormCode=="TemporaryAssignmentForm");
            int numberOfRequest = allrequest.Count();
            if (numberOfRequest <= res.MaxNumberOfTransfer)
            {
                return true;
            }
            return false;
        }



    }
}
