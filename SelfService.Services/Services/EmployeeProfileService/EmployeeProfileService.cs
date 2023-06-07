using AutoMapper;
using SelfService.Domain.Abstraction;
using SelfService.Services.Services.EmployeeProfileService.Dto;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EmployeeProfileService
{
    public class EmployeeProfileService : ServiceResponse, IEmployeeProfileService
    {
        private readonly IEmployeeProfileRepository _employeeProfileRepository;
        private readonly IMapper _mapper;

        public EmployeeProfileService(IEmployeeProfileRepository employeeProfileRepository, IMapper mapper)
        {
            _employeeProfileRepository = employeeProfileRepository;
            _mapper = mapper;
        }

        public async Task<ServiceOutput> GetEmployeeProfile(string userEmail)
        {
            if (string.IsNullOrWhiteSpace(userEmail))
                return GetResponse(null, "ERR_Internal_27", false);

            var employeeProfile = await _employeeProfileRepository.GetAsync(e => e.EmployeeEmail == userEmail);
            if (employeeProfile == null)
                return GetResponse(null, "ERR_Internal_27", false);

            var data = _mapper.Map<GetEmployeeProfileDto>(employeeProfile);
            return GetResponse(data);
        }
    }
}
