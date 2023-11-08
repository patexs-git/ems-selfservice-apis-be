using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.CompensationJobVacancyApplications;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.Services.EMS.Dto;
using SelfService.Services.Services.JobInternal.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.EMS
{
    public class CompensationService : ServiceResponse, ICompensationService
    {
        private readonly IEMSRepository _emsRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly ITransportationConfigurationsRepository _transportationConfigurationsRepository;
        private readonly IK9ConfigurationsRepository _k9ConfigurationsRepository;
        private readonly IRelocationConfigurationsRepository _relocationConfigurationsRepository;
        private readonly IDistantLocationConfigurationsRepository _distantLocationConfigurationsRepository;
        private readonly IHousingConfigurationsRepository _housingConfigurationsRepository;
        private readonly IFieldPortAllowanceConfigurationsRepository _fieldPortAllowanceConfigurationsRepository;
        private readonly IJobVacancyRepository _jobVacancyRepository;


        public CompensationService(IEMSRepository emsRepository,IMapper mapper, IUnitOfWork uow,
             IK9ConfigurationsRepository k9ConfigurationsRepository,
       IRelocationConfigurationsRepository relocationConfigurationsRepository, IDistantLocationConfigurationsRepository distantLocationConfigurationsRepository,
        ITransportationConfigurationsRepository transportationConfigurationsRepository, IHousingConfigurationsRepository housingConfigurationsRepository,
        IFieldPortAllowanceConfigurationsRepository fieldPortAllowanceConfigurationsRepository)
        {
          _emsRepository = emsRepository;
            _mapper = mapper;
            _uow = uow;
            _k9ConfigurationsRepository = k9ConfigurationsRepository;
            _relocationConfigurationsRepository = relocationConfigurationsRepository;
            _distantLocationConfigurationsRepository = distantLocationConfigurationsRepository;
            _transportationConfigurationsRepository = transportationConfigurationsRepository;
            _housingConfigurationsRepository = housingConfigurationsRepository;
            _fieldPortAllowanceConfigurationsRepository = fieldPortAllowanceConfigurationsRepository;
            _jobVacancyRepository = _uow.GetRepository<IJobVacancyRepository>();
        }
        public async Task<ServiceOutput> GetSalaryCompensationForEmployeeByJobId(string employeeId,string jobCode)
        {
            try
            {
                var compensationInfo = await _emsRepository.GetCompensationInfoByEmployeeId(employeeId);
                var compensationInfoData = _mapper.Map<CompensationInfo, GetCompensationInfoDto>(compensationInfo);

                var empInfo = await _emsRepository.GetEmployeeInfoById(employeeId);

                var vacancyJobInfo = await _emsRepository.GetJobInfoByPositionId(jobCode);
                if (vacancyJobInfo == null)
                    return GetResponse(null, null, false);

                var jobdata = _mapper.Map<VacancyJobInfo, GetVacancyJobInfoDto>(vacancyJobInfo);


                CompensationJobDto compansationData = CalculteCompansation(compensationInfoData,
                    jobdata.Grade, jobdata.LocationId, jobCode, empInfo.LocationId);
                compansationData.IsTotalSaleryChange = (compansationData.OldTotalSalary != compansationData.AutoTotalSalary);
                return GetResponse(compansationData);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }

        }

        public async Task<ServiceOutput> GetFillVacancySalaryCompensation(string employeeId, string jobCode)
        {
            try
            {
                var compensationInfo = await _emsRepository.GetCompensationInfoByEmployeeId(employeeId);
                var compensationInfoData = _mapper.Map<CompensationInfo, GetCompensationInfoDto>(compensationInfo);

                var empInfo = await _emsRepository.GetEmployeeInfoById(employeeId);

                //var vacancyJobInfo = await _emsRepository.GetJobInfoByPositionId(jobCode);
                var vacancyJobInfo = await _jobVacancyRepository.FirstOrDefaultAsync(x => x.Code == jobCode);
                if (vacancyJobInfo == null)
                    return GetResponse(null, null, false);

                //var jobdata = _mapper.Map<JobVacancy, GetVacancyJobInfoDto>(vacancyJobInfo);


                CompensationJobDto compansationData = CalculteCompansation(compensationInfoData,
                    vacancyJobInfo.PayGradCode, vacancyJobInfo.LocationCode, jobCode.ToString(), empInfo.LocationId);
                compansationData.IsTotalSaleryChange = (compansationData.OldTotalSalary != compansationData.AutoTotalSalary);
                return GetResponse(compansationData);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }

        }



        #region private Mehod
        private CompensationJobDto CalculteCompansation(GetCompensationInfoDto compensationEmpInfoData, 
            string futureGrade, string locationId, string jobTitleId, string empLocation)
        {
            CompensationJobDto compansationData = new CompensationJobDto();
            compansationData.FutureGrade = futureGrade;

            if (compansationData.FutureGrade.ToString() != compensationEmpInfoData.Grade)
            {
                float OldBasicSalary = compensationEmpInfoData != null ? float.Parse(compensationEmpInfoData.BasicSalary) : 0;
                compansationData.FutureBasicSalary = GetBasicSalary(OldBasicSalary);
                compansationData.AutoBasicSalary = compansationData.FutureBasicSalary;
                if (compansationData.FutureBasicSalary != OldBasicSalary)
                { GetONewCompensationHousingAndTransportationForJobVacancyApp(compansationData); }
                else { GetOldCompensationHousingAndTransportationForJobVacancyApp(compensationEmpInfoData, compansationData); }
            }

            else
            {
                GetOldCompensationHousingAndTransportationForJobVacancyApp(compensationEmpInfoData, compansationData);
            }

            GetOldCompensationForJobVacancyApp(compensationEmpInfoData, compansationData);
            GetNewCompensationAlowanceChangingForJobVacancyApp(compansationData, locationId, jobTitleId, empLocation);

            return compansationData;
        }
        private float GetBasicSalary(float oldBasicSalary)
        {
            float alwanseInBaasicSalary = (oldBasicSalary * ((float)10 / 100));
            float BaasicSalaryAfterlwanse = oldBasicSalary + alwanseInBaasicSalary;      
            return BaasicSalaryAfterlwanse;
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
        private float GetK9(float basicSalary, string locationId,string jobTitleId)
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
        private void GeRelocationAllowance(CompensationJobDto compansationData, string locationId, string empLocation)
        {
            float relocationAllowanc = 0;
            var relocationAllowanceRepo = _relocationConfigurationsRepository.Get(x => x.LocationCode == locationId);

            var relocationEmp = _relocationConfigurationsRepository.Get(x => x.LocationCode == empLocation);

            if (relocationAllowanceRepo != null && relocationEmp != null)
            {
                compansationData.KilosNumber = (float)CalulateKiloNumbersLocation((double)relocationAllowanceRepo.Latitude.Value, (double)relocationAllowanceRepo.Longitude.Value, (double)relocationEmp.Latitude.Value, (double)relocationEmp.Longitude.Value);
                if (compansationData.KilosNumber >= 80)
                {
                    relocationAllowanc = (compansationData.FutureBasicSalary * ((float)relocationAllowanceRepo.Percentage.Value / 100));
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

            compansationData.FutureReaLocationAllowance = relocationAllowanc;
        }
        private void GetOldCompensationForJobVacancyApp(GetCompensationInfoDto compensationEmpInfoData, CompensationJobDto compansationData)
        {
            if (compensationEmpInfoData != null)
            {
                compansationData.OldBasicSalary = float.Parse(compensationEmpInfoData.BasicSalary);
                compansationData.OldHousingAllowance = float.Parse(compensationEmpInfoData.HousingAllowance);
                compansationData.OldTransportationAllowance = float.Parse(compensationEmpInfoData.TransportationAllowance);
                compansationData.OldK9 = float.Parse(compensationEmpInfoData.K_9);
                compansationData.OldFieldPortAllowance = float.Parse(compensationEmpInfoData.FieldPortAllowance);
                compansationData.OldDistantLocationAllowance = float.Parse(compensationEmpInfoData.DistantLocationAllowance);
                compansationData.OldReaLocationAllowance = 0;
                compansationData.OldTotalSalary = float.Parse(compensationEmpInfoData.TotalSalary);
                compansationData.OldGrade = compensationEmpInfoData.Grade;
            }
            //return compansationData;

        }
        private void GetNewCompensationAlowanceChangingForJobVacancyApp( CompensationJobDto compansationData,string locationId,string jobTitleId, string empLocation)
        {
            compansationData.FutureK9 = GetK9(compansationData.FutureBasicSalary, locationId, jobTitleId);
            compansationData.FutureFieldPortAllowance = GetFieldPortAllowance(compansationData.FutureBasicSalary, locationId, jobTitleId);
            compansationData.FutureDistantLocationAllowance = GetDistantLocationAllowance(compansationData.FutureBasicSalary, locationId);
            GeRelocationAllowance(compansationData, locationId, empLocation);
            compansationData.FutureTotalSalary = (compansationData.FutureBasicSalary + compansationData.FutureHousingAllowance + compansationData.FutureTransportationAllowance + compansationData.FutureK9 + compansationData.FutureFieldPortAllowance + compansationData.FutureDistantLocationAllowance + compansationData.FutureReaLocationAllowance);
            //  compansationData.KilosNumber = 0;
            compansationData.AutoK9 = compansationData.FutureK9;
            compansationData.AutoFieldPortAllowance = compansationData.FutureFieldPortAllowance;
            compansationData.AutoDistantLocationAllowance = compansationData.FutureDistantLocationAllowance;
            compansationData.AutoReaLocationAllowance = compansationData.FutureReaLocationAllowance;
            compansationData.AutoTotalSalary = compansationData.FutureTotalSalary;
        }
        private void GetOldCompensationHousingAndTransportationForJobVacancyApp(GetCompensationInfoDto compensationEmpInfoData, CompensationJobDto compansationData)
        {
            compansationData.FutureHousingAllowance = float.Parse(compensationEmpInfoData.HousingAllowance);
            compansationData.FutureTransportationAllowance = float.Parse(compensationEmpInfoData.TransportationAllowance);
            compansationData.AutoHousingAllowance = compansationData.FutureHousingAllowance;
            compansationData.AutoTransportationAllowance = compansationData.FutureTransportationAllowance;
            compansationData.FutureBasicSalary = compansationData.AutoBasicSalary = float.Parse(compensationEmpInfoData.BasicSalary);
        }
        private void GetONewCompensationHousingAndTransportationForJobVacancyApp(CompensationJobDto compansationData)
        {
            compansationData.FutureHousingAllowance = GetHousingAllowance(compansationData.FutureBasicSalary);
            compansationData.FutureTransportationAllowance = GetTransportationAllowance(compansationData.FutureBasicSalary);
            compansationData.AutoHousingAllowance = compansationData.FutureHousingAllowance;
            compansationData.AutoTransportationAllowance = compansationData.FutureTransportationAllowance;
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
