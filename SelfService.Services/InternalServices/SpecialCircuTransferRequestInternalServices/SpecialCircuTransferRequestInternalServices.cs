using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using SelfService.Services.Helpers.JsonHelper;
using SelfService.Services.InternalServices.SpecialCircuTransferRequestInternalServices.Dto;
using SelfService.Services.Services.AdminDashboard.Enum;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Action = SelfService.Entities.Entities.Action;
using ActionEnum = SelfService.Domain.Enum.Action;

namespace SelfService.Services.InternalServices.SpecialCircuTransferRequestInternalServices
{
    public class SpecialCircuTransferRequestInternalServices : ISpecialCircuTransferRequestInternalServices
    {
        private readonly ISpecialCircuTransferRequestRepository _specialCircuTransferRequestRepository;
        private readonly IPendingOnRepository _pendingOnRepository;
        private readonly ITaskRepository _taskRepository;

        public SpecialCircuTransferRequestInternalServices(ISpecialCircuTransferRequestRepository specialCircuTransferRequestRepository, IPendingOnRepository pendingOnRepository, ITaskRepository taskRepository)
        {
            _specialCircuTransferRequestRepository = specialCircuTransferRequestRepository;
            _pendingOnRepository = pendingOnRepository;
            _taskRepository = taskRepository;
        }

        /// <summary>
        /// Levels in the order
        /// Level 1 : Job Title
        /// Level 2 : Sector
        /// Level 3 : General Department
        /// Level 4 : Department
        /// Level 5 : Division
        /// </summary>
        /// <returns></returns>
        public async Task<TransferSpecialCircuLevelConfigCommonModel> GetByCriteria(MachMapReqDto machMapReqDto)
        {
            #region old
            //// for all levels
            //var result = await _specialCircuTransferRequestRepository.GetAsync(PredicateBuilderFunction(machMapReqDto, Level.Level5));

            //if (result == null) // for first 4 levels
            //    result = await _specialCircuTransferRequestRepository.GetAsync(PredicateBuilderFunction(machMapReqDto, Level.Level4));

            //if (result == null) // for first 3 levels
            //    result = await _specialCircuTransferRequestRepository.GetAsync(PredicateBuilderFunction(machMapReqDto, Level.Level3));

            //if (result == null) // for first 2 levels
            //    result = await _specialCircuTransferRequestRepository.GetAsync(PredicateBuilderFunction(machMapReqDto, Level.Level2));

            //if (result == null) // for first level only
            //    result = await _specialCircuTransferRequestRepository.GetAsync(PredicateBuilderFunction(machMapReqDto, Level.Level1));

            //return result;
            #endregion

            #region last
            var data = (await _specialCircuTransferRequestRepository.GetAllAsync()).Select(s => s.SPCircTransReqLevelConfigrationDetails);
            var list = new List<TransferSpecialCircuLevelConfigCommonModel>();
            foreach (var item in data)
            {
                list.AddRange(JsonHelper.FromDelimitedJson<TransferSpecialCircuLevelConfigCommonModel>(new StringReader(item)).ToList());
            }

            var result = list.Where(x => x.JobTitel.Id == machMapReqDto.JobTitelId && x.Sector.Id == machMapReqDto.SectorId && x.GeneralDepartment.Id == machMapReqDto.GeneralDepId &&
                x.Department.Id == machMapReqDto.DepartmentId && x.Division.Id == machMapReqDto.DivisionId).FirstOrDefault();
            if (result == null)
            {
                result = list.Where(x => x.JobTitel.Id == machMapReqDto.JobTitelId && x.Sector.Id == machMapReqDto.SectorId && x.GeneralDepartment.Id == machMapReqDto.GeneralDepId &&
                    x.Department.Id == machMapReqDto.DepartmentId && x.Division.Id == null).FirstOrDefault();
            }
            if (result == null)
            {
                result = list.Where(x => x.JobTitel.Id == machMapReqDto.JobTitelId && x.Sector.Id == machMapReqDto.SectorId && x.GeneralDepartment.Id == machMapReqDto.GeneralDepId &&
                    x.Department.Id == null && x.Division.Id == null).FirstOrDefault();
            }
            if (result == null)
            {
                result = list.Where(x => x.JobTitel.Id == machMapReqDto.JobTitelId && x.Sector.Id == machMapReqDto.SectorId && x.GeneralDepartment.Id == null &&
                    x.Department.Id == null && x.Division.Id == null).FirstOrDefault();
            }
            return result;
            #endregion

        }

        public async Task<string> GetNextApproval(Request request, Action action, bool isInitiateRequest, string nextApprovalfromPayload = null)
        {
            string focalPointId = string.Empty;
            string jobTitleId = string.Empty;
            if (isInitiateRequest) // In Initiate Request
                jobTitleId = PendingOn.EMSMobilityTeam;
            else
            {
                if (request.SubmittedRowDataJson.Contains(CondSpecialCaseType.Social))
                    return focalPointId;
                var pendingOn = await _pendingOnRepository.GetAsync(c => c.Id == request.RequestPendingOnId);
                if (pendingOn == null)
                    return focalPointId;
                if (pendingOn.PendingOnCode == PendingOn.EMSMobilityTeam && action.ActionCode == ActionEnum.Approve)
                {
                    var tasks = await _taskRepository.FindAllAsync(t => t.RequestId == request.Id, null,
                            src => src.Include(s => s.TakenAction));
                    var taskActionCodes = tasks.Select(t => t.TakenAction?.ActionCode);
                    if (taskActionCodes.Contains(ActionEnum.LowRisk) || taskActionCodes.Contains(ActionEnum.HighRisk))
                        return focalPointId;
                    jobTitleId = PendingOn.EMSMedicalInsurance;
                }
                else if (pendingOn.PendingOnCode == PendingOn.EMSMedicalInsurance && (action.ActionCode == ActionEnum.LowRisk || action.ActionCode == ActionEnum.HighRisk || action.ActionCode == ActionEnum.Send))
                    jobTitleId = PendingOn.EMSMobilityTeam;
                else if (pendingOn.PendingOnCode == PendingOn.EMSSpecialCircumstancesGroup)
                {
                    if (action.ActionCode == ActionEnum.Approve || action.ActionCode == ActionEnum.Send)
                        jobTitleId = PendingOn.EMSHRBusinessPartner;
                    if (action.ActionCode == ActionEnum.SendBack || action.ActionCode == ActionEnum.NeedMoreInfo)
                        jobTitleId = PendingOn.EMSMedicalInsurance;
                }
                else if ((pendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner) ||
                    (pendingOn.PendingOnCode == PendingOn.EMSPayroll && (action.ActionCode == ActionEnum.SendBack || action.ActionCode == ActionEnum.NeedMoreInfo)))
                    jobTitleId = PendingOn.EMSCompensation;
                else if (pendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance && (action.ActionCode == ActionEnum.SendBack || action.ActionCode == ActionEnum.NeedMoreInfo))
                    if (string.IsNullOrEmpty(nextApprovalfromPayload) || nextApprovalfromPayload != PendingOn.EMSHRBusinessPartner)
                        return null;
                    else
                        jobTitleId = PendingOn.EMSHRBusinessPartner;
                if (string.IsNullOrEmpty(jobTitleId))
                    return focalPointId;
            }
            var submittedData = JsonConvert.DeserializeObject<InitiateRequestDto[]>(request?.SubmittedRowDataJson);
            var specialCircumstancesTransferRequest = (SpecialCircumstancesTransferRequestDto)JsonConvert.DeserializeObject<SpecialCircumstancesTransferRequestDto>(submittedData[1].value[0].ToString().Trim());
            var data = await GetByCriteria(new MachMapReqDto
            {
                JobTitelId = jobTitleId,
                SectorId = specialCircumstancesTransferRequest.Sector.Id,
                GeneralDepId = specialCircumstancesTransferRequest.GeneralDepartment.Id,
                DepartmentId = specialCircumstancesTransferRequest.Department != null ? specialCircumstancesTransferRequest?.Department.Id : null, //fixing after update department to optional field
                DivisionId = specialCircumstancesTransferRequest.Division != null ? specialCircumstancesTransferRequest?.Division.Id : null //fixing after update divition to optional field
            });
            if (data == null)
                return focalPointId;
            //var transferSpecialCircuLevelConfig = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(data.SPCircTransReqLevelConfigrationDetails);
            //return transferSpecialCircuLevelConfig.FocalPoint.Id;
            return data.FocalPoint.Id;
        }

        #region Helper
        //private Expression<Func<SpecialCircuTransferRequest, bool>> PredicateBuilderFunction(MachMapReqDto machMapReqDto, Level level)
        //{
        //    var predicate = PredicateBuilder.New<SpecialCircuTransferRequest>(true);
        //    if (level == Level.Level1 || level == Level.Level2 || level == Level.Level3 || level == Level.Level4 || level == Level.Level5)
        //    {
        //        predicate = predicate.And(r => (JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(r.SPCircTransReqLevelConfigrationDetails)).JobTitel.Id == machMapReqDto.JobTitelId);
        //        predicate = predicate.And(r => (JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(r.SPCircTransReqLevelConfigrationDetails)).Sector.Id == machMapReqDto.SectorId);
        //    }

        //    if (level == Level.Level3 || level == Level.Level4 || level == Level.Level5)
        //    {
        //        predicate = predicate.And(r => (JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(r.SPCircTransReqLevelConfigrationDetails)).GeneralDepartment.Id == machMapReqDto.GeneralDepId);
        //    }

        //    if (level == Level.Level4 || level == Level.Level5)
        //    {
        //        predicate = predicate.And(r => (JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(r.SPCircTransReqLevelConfigrationDetails)).Department.Id == machMapReqDto.DepartmentId);
        //    }

        //    if (level == Level.Level5)
        //    {
        //        predicate = predicate.And(r => (JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(r.SPCircTransReqLevelConfigrationDetails)).Division.Id == machMapReqDto.DivisionId);
        //    }

        //    switch (level)
        //    {
        //        case Level.Level1:
        //        case Level.Level2:
        //            predicate = predicate.And(r => (JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(r.SPCircTransReqLevelConfigrationDetails)).GeneralDepartment.Id == null);
        //            predicate = predicate.And(r => (JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(r.SPCircTransReqLevelConfigrationDetails)).Department.Id == null);
        //            predicate = predicate.And(r => (JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(r.SPCircTransReqLevelConfigrationDetails)).Division.Id == null);
        //            break;

        //        case Level.Level3:
        //            predicate = predicate.And(r => (JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(r.SPCircTransReqLevelConfigrationDetails)).Department.Id == null);
        //            predicate = predicate.And(r => (JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(r.SPCircTransReqLevelConfigrationDetails)).Division.Id == null);
        //            break;

        //        case Level.Level4:
        //            predicate = predicate.And(r => (JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(r.SPCircTransReqLevelConfigrationDetails)).Division.Id == null);
        //            break;
        //    }

        //    return predicate;
        //}
        #endregion
    }
}
