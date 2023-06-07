using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EmployeeEvaluationService.Dto;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EmployeeEvaluationService
{
    public class EmployeeEvaluationService :
        CrudService<EmployeeEvaluation, AddEmployeeEvaluationDto, EmployeeEvaluationDto>, IEmployeeEvaluationService
    {
        #region fields

        private readonly ILogger<EmployeeEvaluationService> _logger;

        #endregion fields


        #region Constructors

        public EmployeeEvaluationService(IServiceBaseParameter<EmployeeEvaluation, Guid?> parameters,
            ILogger<EmployeeEvaluationService> logger) : base(parameters)
        {
            _logger = logger;
        }

        #endregion Constructors


        #region Public Methods

        public async Task<ServiceOutput> GetEmployeeEvaluations(string employeeId)
        {
            var employeeEvaluations = (await Repository.FindAllAsync(x => x.EmployeeId == employeeId,
                    orderBy: q => q.OrderBy(t => Convert.ToInt32(t.EvaluationYear))))
                .ToList();
            if (employeeEvaluations.Count() > 3)
            {
                employeeEvaluations = employeeEvaluations.Skip(Math.Max(0, employeeEvaluations.Count() - 3)).Take(3).ToList();
            }
            if (employeeEvaluations.Count <= 0) return GetResponse(false, "ERR_Internal_28", false);
            var data =
                Mapper.Map<IEnumerable<EmployeeEvaluation>, IEnumerable<EmployeeEvaluationDto>>(
                    employeeEvaluations);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> ValidateEmployeeGrievanceAndComplains(string employeeId)
        {
            var employeeEvaluation = await Repository.FirstOrDefaultAsync(x =>
                x.EmployeeId == employeeId && ( x.EvaluationYear == DateTime.Now.Year.ToString()|| (x.EvaluationYear == (DateTime.Now.Year - 1).ToString())));
            if(employeeEvaluation==null)
            {
                return GetResponse(false, "ERR_Internal_28", false);
            }

            if (employeeEvaluation.EvaluationDate != null &&
                (DateTime.Now.Date - employeeEvaluation.EvaluationDate.Value.Date).TotalDays <= 15)
            {
                return GetResponse(true);
            }

            return GetResponse(false, "ERR_Internal_29", false);
        }

        #endregion Public Methods


        #region Private Methods

        #endregion Private Methods
    }
}