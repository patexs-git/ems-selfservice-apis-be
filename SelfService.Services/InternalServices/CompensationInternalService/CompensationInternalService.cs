using SelfService.Domain.Abstraction;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Services.InternalServices.CompensationInternalService.Dto;
using System;
using System.Threading.Tasks;

namespace SelfService.Services.InternalServices.CompensationInternalService
{
    public class CompensationInternalService : ICompensationInternalService
    {
        private readonly IEMSRepository _emsRepository;
        private readonly IK9ConfigurationsRepository _k9ConfigurationsRepository;
        private readonly IHousingConfigurationsRepository _housingConfigurationsRepository;
        private readonly IRelocationConfigurationsRepository _relocationConfigurationsRepository;
        private readonly ITransportationConfigurationsRepository _transportationConfigurationsRepository;
        private readonly IDistantLocationConfigurationsRepository _distantLocationConfigurationsRepository;
        private readonly IFieldPortAllowanceConfigurationsRepository _fieldPortAllowanceConfigurationsRepository;

        public CompensationInternalService(IEMSRepository emsRepository, IK9ConfigurationsRepository k9ConfigurationsRepository, IHousingConfigurationsRepository housingConfigurationsRepository, IRelocationConfigurationsRepository relocationConfigurationsRepository,
            ITransportationConfigurationsRepository transportationConfigurationsRepository, IDistantLocationConfigurationsRepository distantLocationConfigurationsRepository, IFieldPortAllowanceConfigurationsRepository fieldPortAllowanceConfigurationsRepository)
        {
            _emsRepository = emsRepository;
            _k9ConfigurationsRepository = k9ConfigurationsRepository;
            _housingConfigurationsRepository = housingConfigurationsRepository;
            _relocationConfigurationsRepository = relocationConfigurationsRepository;
            _transportationConfigurationsRepository = transportationConfigurationsRepository;
            _distantLocationConfigurationsRepository = distantLocationConfigurationsRepository;
            _fieldPortAllowanceConfigurationsRepository = fieldPortAllowanceConfigurationsRepository;
        }

        public async Task<GetEmployeeCompensationDto> GetAutoFutureEmployeeCompensation(string employeeId, string futurePositionCode)
        {
            try
            {
                var employeeCompensation = await _emsRepository.GetCompensationInfoByEmployeeId(employeeId);
                if (employeeCompensation == null)
                    return null;

                var currentEmployeeCompensation = new CurrentEmployeeCompensationDto
                {
                    Grade = employeeCompensation?.Grade,
                    BasicSalary = float.TryParse(employeeCompensation?.BasicSalary, out float basicSalary) ? basicSalary : 0,
                    DistantLocationAllowance = float.TryParse(employeeCompensation?.DistantLocationAllowance, out float distantLocationAllowance) ? distantLocationAllowance : 0,
                    FieldPortAllowance = float.TryParse(employeeCompensation?.FieldPortAllowance, out float fieldPortAllowance) ? fieldPortAllowance : 0,
                    HousingAllowance = float.TryParse(employeeCompensation?.HousingAllowance, out float housingAllowance) ? housingAllowance : 0,
                    K9 = float.TryParse(employeeCompensation?.K_9, out float k9) ? k9 : 0,
                    TransportationAllowance = float.TryParse(employeeCompensation?.TransportationAllowance, out float transportationAllowance) ? transportationAllowance : 0,
                    TotalSalary = float.TryParse(employeeCompensation?.TotalSalary, out float totalSalary) ? totalSalary : 0,
                };

                var empInfo = await _emsRepository.GetEmployeeInfoById(employeeId);

                var jobInfo = await _emsRepository.GetJobInfoByPositionId(futurePositionCode);
                if (jobInfo == null)
                    return null;

                var futureEmployeeCompansation = CalculteCompansation(currentEmployeeCompensation, jobInfo.GradeEn, jobInfo.LocationId, futurePositionCode, empInfo.LocationId);

                return new GetEmployeeCompensationDto
                {
                    CurrentEmployeeCompensation = currentEmployeeCompensation,
                    AutoFutureEmployeeCompensation = futureEmployeeCompansation
                };
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #region Helper
        private AutoFutureEmployeeCompensationDto CalculteCompansation(CurrentEmployeeCompensationDto currentEmployeeCompensation,
            string futureGrade, string futureLocationId, string futurePositionCode, string empLocation)
        {
            var futureEmployeeCompansation = new AutoFutureEmployeeCompensationDto();
            futureEmployeeCompansation.Grade = futureGrade;

            if (futureEmployeeCompansation.Grade.ToString() != currentEmployeeCompensation.Grade)
            {
                float oldBasicSalary = currentEmployeeCompensation != null ? currentEmployeeCompensation.BasicSalary : 0;
                futureEmployeeCompansation.BasicSalary = GetBasicSalary(oldBasicSalary);
                if (futureEmployeeCompansation.BasicSalary != oldBasicSalary)
                {
                    CalculateFutureHousingAndTransportationAllowances(futureEmployeeCompansation);
                }
                else
                {
                    SetFutureHousingAndTransportationAllowances(currentEmployeeCompensation, futureEmployeeCompansation);
                }
            }

            else
            {
                SetFutureHousingAndTransportationAllowances(currentEmployeeCompensation, futureEmployeeCompansation);
            }

            SetRemainingFutureAllowances(futureEmployeeCompansation, futureLocationId, futurePositionCode, empLocation);

            return futureEmployeeCompansation;
        }
        private float GetBasicSalary(float oldBasicSalary)
        {
            float alwanseInBaasicSalary = (oldBasicSalary * ((float)10 / 100));
            float BaasicSalaryAfterlwanse = oldBasicSalary + alwanseInBaasicSalary;
            return BaasicSalaryAfterlwanse;
        }
        private void CalculateFutureHousingAndTransportationAllowances(AutoFutureEmployeeCompensationDto futureEmployeeCompansation)
        {
            futureEmployeeCompansation.HousingAllowance = GetHousingAllowance(futureEmployeeCompansation.BasicSalary);
            futureEmployeeCompansation.TransportationAllowance = GetTransportationAllowance(futureEmployeeCompansation.BasicSalary);
        }
        private void SetFutureHousingAndTransportationAllowances(CurrentEmployeeCompensationDto currentEmployeeCompensation, AutoFutureEmployeeCompensationDto futureEmployeeCompansation)
        {
            futureEmployeeCompansation.HousingAllowance = currentEmployeeCompensation.HousingAllowance;
            futureEmployeeCompansation.TransportationAllowance = currentEmployeeCompensation.TransportationAllowance;
            futureEmployeeCompansation.BasicSalary = currentEmployeeCompensation.BasicSalary;
        }
        private void SetRemainingFutureAllowances(AutoFutureEmployeeCompensationDto futureEmployeeCompansation, string futureLocationId, string futurePositionCode, string empLocation)
        {
            futureEmployeeCompansation.K9 = GetK9(futureEmployeeCompansation.BasicSalary, futureLocationId, futurePositionCode);
            futureEmployeeCompansation.FieldPortAllowance = GetFieldPortAllowance(futureEmployeeCompansation.BasicSalary, futureLocationId, futurePositionCode);
            futureEmployeeCompansation.DistantLocationAllowance = GetDistantLocationAllowance(futureEmployeeCompansation.BasicSalary, futureLocationId);
            GeRelocationAllowance(futureEmployeeCompansation, futureLocationId, empLocation);
            futureEmployeeCompansation.TotalSalary = (futureEmployeeCompansation.BasicSalary + futureEmployeeCompansation.HousingAllowance + futureEmployeeCompansation.TransportationAllowance + futureEmployeeCompansation.K9 + futureEmployeeCompansation.FieldPortAllowance + futureEmployeeCompansation.DistantLocationAllowance + futureEmployeeCompansation.ReLocationAllowance);
        }
        private float GetHousingAllowance(float basicSalary)
        {
            float housingAllowance = (basicSalary * ((float)25 / 100));

            var jobVacance = _housingConfigurationsRepository.Get();
            if (jobVacance != null)
            {
                if (housingAllowance > jobVacance.MaxsSlary)
                {
                    housingAllowance = jobVacance.MaxsSlary.Value;
                }
                if (housingAllowance < jobVacance.MinSalary)
                {
                    housingAllowance = jobVacance.MinSalary.Value;
                }
            }

            return housingAllowance;
        }
        private float GetTransportationAllowance(float basicSalary)
        {
            float transportationAllowance = (basicSalary * ((float)10 / 100));

            var jobVacance = _transportationConfigurationsRepository.Get();
            if (jobVacance != null)
            {
                if (transportationAllowance > jobVacance.MaxsSlary)
                {
                    transportationAllowance = jobVacance.MaxsSlary.Value;
                }
                if (transportationAllowance < jobVacance.MinSalary)
                {
                    transportationAllowance = jobVacance.MinSalary.Value;
                }
            }

            return transportationAllowance;
        }
        private float GetK9(float basicSalary, string locationId, string jobTitleId)
        {
            float housingAllowance = 0;
            var k9ConfigurationsRepo = _k9ConfigurationsRepository.Get(x => x.LocationCode == locationId && x.PositionCode == jobTitleId);

            if (k9ConfigurationsRepo != null)
            {
                housingAllowance = (basicSalary * ((float)k9ConfigurationsRepo.Percentage.Value / 100));

                if (housingAllowance > k9ConfigurationsRepo.MaxsSlary)
                {
                    housingAllowance = k9ConfigurationsRepo.MaxsSlary.Value;
                }
                if (housingAllowance < k9ConfigurationsRepo.MinSalary)
                {
                    housingAllowance = k9ConfigurationsRepo.MinSalary.Value;
                }
            }

            return housingAllowance;
        }
        private float GetFieldPortAllowance(float basicSalary, string locationId, string jobTitleId)
        {
            float distantLocationAllowanc = 0;
            var fieldPortAllowanceRepo = _fieldPortAllowanceConfigurationsRepository.Get(x => x.LocationCode == locationId && x.PositionCode == jobTitleId);

            if (fieldPortAllowanceRepo != null)
            {
                distantLocationAllowanc = (basicSalary * ((float)fieldPortAllowanceRepo.Percentage.Value / 100));

                if (distantLocationAllowanc > fieldPortAllowanceRepo.MaxsSlary)
                {
                    distantLocationAllowanc = fieldPortAllowanceRepo.MaxsSlary.Value;
                }
                if (distantLocationAllowanc < fieldPortAllowanceRepo.MinSalary)
                {
                    distantLocationAllowanc = fieldPortAllowanceRepo.MinSalary.Value;
                }
            }

            return distantLocationAllowanc;
        }
        private float GetDistantLocationAllowance(float basicSalary, string locationId)
        {
            float distantLocationAllowanc = 0;
            var distantLocationAllowanceRepo = _distantLocationConfigurationsRepository.Get(x => x.LocationCode == locationId);

            if (distantLocationAllowanceRepo != null)
            {
                distantLocationAllowanc = (basicSalary * ((float)distantLocationAllowanceRepo.Percentage.Value / 100));

                if (distantLocationAllowanc > distantLocationAllowanceRepo.MaxsSlary)
                {
                    distantLocationAllowanc = distantLocationAllowanceRepo.MaxsSlary.Value;
                }
                if (distantLocationAllowanc < distantLocationAllowanceRepo.MinSalary)
                {
                    distantLocationAllowanc = distantLocationAllowanceRepo.MinSalary.Value;
                }
            }

            return distantLocationAllowanc;
        }
        private void GeRelocationAllowance(AutoFutureEmployeeCompensationDto futureEmployeeCompansation, string locationId, string empLocation)
        {
            float relocationAllowanc = 0;
            var relocationAllowanceRepo = _relocationConfigurationsRepository.Get(x => x.LocationCode == locationId);

            var relocationEmp = _relocationConfigurationsRepository.Get(x => x.LocationCode == empLocation);

            if (relocationAllowanceRepo != null && relocationEmp != null)
            {
                futureEmployeeCompansation.KilosNumber = (float)CalulateKiloNumbersLocation((double)relocationAllowanceRepo.Latitude.Value, (double)relocationAllowanceRepo.Longitude.Value, (double)relocationEmp.Latitude.Value, (double)relocationEmp.Longitude.Value);
                if (futureEmployeeCompansation.KilosNumber >= 80)
                {
                    relocationAllowanc = (futureEmployeeCompansation.BasicSalary * ((float)relocationAllowanceRepo.Percentage.Value / 100));
                    if (relocationAllowanc > relocationAllowanceRepo.MaxsSlary)
                    {
                        relocationAllowanc = relocationAllowanceRepo.MaxsSlary.Value;
                    }
                    if (relocationAllowanc < relocationAllowanceRepo.MinSalary)
                    {
                        relocationAllowanc = relocationAllowanceRepo.MinSalary.Value;
                    }
                }

            }

            futureEmployeeCompansation.ReLocationAllowance = relocationAllowanc;
        }
        private double CalulateKiloNumbersLocation(double lat1, double lon1, double lat2, double lon2)
        {
            double dist = 0;

            if ((lat1 == lat2) && (lon1 == lon2))
            {
                return 0;
            }

            double theta = lon1 - lon2;
            dist = Math.Sin(deg2rad(lat1)) * Math.Sin(deg2rad(lat2)) + Math.Cos(deg2rad(lat1)) * Math.Cos(deg2rad(lat2)) * Math.Cos(deg2rad(theta));
            dist = Math.Acos(dist);
            dist = rad2deg(dist);
            dist = dist * 60 * 1.1515; //for calculate distance
            dist = dist * 1.609344;//for calculate distance by Kilo Numbers

            return dist;
        }
        private double deg2rad(double deg)
        {
            return (deg * Math.PI / 180.0);
        }
        private double rad2deg(double rad)
        {
            return (rad / Math.PI * 180.0);
        }
        #endregion
    }
}
