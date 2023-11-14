using SelfService.Domain.DTO.EMSFillVacancy;
using SelfService.Domain.DTO.MobilityCandidatesFillingVacancyDto;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.BpmCandidatesFillingVacancy;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSFillVacancyService
{
    public interface IEMSFillVacancyService
    {
        Task<ServiceOutput> GetVacancyList(FillVacancyListFilterDto filter);
        Task<ServiceOutput> GetVacancyDetails(string code); //Dto to be implemented
        Task<ServiceOutput> CreateFillVacancyRequest(FillVacancyRequestDto fillVacancyRequest); 
        Task<ServiceOutput> UpdateFillVacancyRequest(FillVacancyUpdateRequestDto fillVacancyRequest);
        Task<ServiceOutput> GetVacancyCandidatesPerRequest(FillVacancyCandidateFilterDto filter);
        Task<ServiceOutput> SaveVacancyCandidate(FillVacancyCandidateDto Candidate);
        Task<ServiceOutput> SetVacancySelectedCandidate(GetUnSelectedCandidatesReq req);
        Task<ServiceOutput> BpmFetchVacancyCandidates(BpmCandidatesFillingVacancyReq bpmCandidatesFillingVacancyReq);
        Task<ServiceOutput> BpmGetScoreCandidatesEmpIds(CandidatesFillingVacancyByEmpIdsReq candidatesFillingVacancyByEmpIdsReq);
        bool UpdateCadidateVacancy( string requestOrder);
        Task<ServiceOutput> GetVacancyCandidate(GetCandidatesVacancyReq filter);
        Task<ServiceOutput> GetCandidateDetials(GetCandidateDetialsReq candidatesDetialsReq);
        Task<ServiceOutput> GetAllVacancy();
        Task<ServiceOutput> GetAllLocation();
        Task<ServiceOutput> GetAllSector();
        Task<ServiceOutput> GetAllCandidatesJobTitles(string RequestOrder);
        Task<ServiceOutput> GetAllCandidatesLocations(string RequestOrder);
        Task<ServiceOutput> GetUnSelectedVacancyCandidates(GetUnSelectedCandidatesReq filter);
        Task<ServiceOutput> GetSelectedVacancyCandidate(string RequestId);
        Task<ServiceOutput> SaveVacancyCandidatesSelectionReasons(SaveCandidatesSelectionReasons candidatesList);
        Task<ServiceOutput> ExportJobVacancies(FillVacancyListFilterDto filter);
        Task<ServiceOutput> ExportJobVacancyCandidates(string requestOrder);
        Task<ServiceOutput> UpdateEMSFillVacancyStatus(int StatusId, string requestOrder);
    }
}
