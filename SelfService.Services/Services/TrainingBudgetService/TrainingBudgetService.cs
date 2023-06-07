using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestSharp;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Domain.Enum;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Services.Services.SystemConfigurationsService.Dto;
using SelfService.Services.Services.TrainingBudgetService.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Entities;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.TrainingBudgetService
{
    public class TrainingBudgetService : ServiceResponse, ITrainingBudgetService
    {
        private readonly ITrainingBudgetRepository _trainingBudgetRepository;
        private readonly IIRequestRepository _requestRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly ICourseTrainingBudgetRepository _courseTrainingBudgetRepository;
        private readonly IUnitOfWork _uow;
        private readonly IStatusRepository _statusRepository;
        private readonly MicroServicesUrls _microServicesUrls;
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly ILogger _logger;

        public TrainingBudgetService(ITrainingBudgetRepository trainingBudgetRepository, IIRequestRepository requestRepository
            , ICourseRepository courseRepository, ICourseTrainingBudgetRepository courseTrainingBudgetRepository, IUnitOfWork unitOfWork
            , MicroServicesUrls microServicesUrls, IRestSharpContainer restSharpContainer, ILogger<TrainingBudgetService> logger)
        {
            _trainingBudgetRepository = trainingBudgetRepository;
            _requestRepository = requestRepository;
            _courseRepository = courseRepository;
            _courseTrainingBudgetRepository = courseTrainingBudgetRepository;
            _uow = unitOfWork;
            _statusRepository = _uow.GetRepository<IStatusRepository>();
            _microServicesUrls = microServicesUrls;
            _restSharpContainer = restSharpContainer;
            _logger = logger;
        }

        public async Task<ServiceOutput> GetEmployeeTrainingBudget(string userId)
        {
            var respone = await _trainingBudgetRepository.GetEmployeeTrainingBudget(userId);
            return
                 GetResponse(respone is null ? null : new TrainingBudgetDto { StartDate = respone.StartDate, EndDate = respone.EndDate, RemainingBudget = respone.RemainingBudget.ToString() });
        }

        public async Task<ServiceOutput> ValidateSubmitOfTrainingBudgetRequest(ValidateSubmitOfTrainingBudgetRequest validateSubmitOfTrainingBudgetRequest)
        {
            ValidateSubmitOfTrainingBudgetResponse validateSubmitOfTrainingBudgetResponse = new ValidateSubmitOfTrainingBudgetResponse();
            /* Check that there is no training request is in-progress as Employee can not apply for training while another in-progress */
            int requestsCount = await _requestRepository.Query()
                .Where(t => t.ServiceId == new Guid(validateSubmitOfTrainingBudgetRequest.ServiceId)
                   && t.FormCode == validateSubmitOfTrainingBudgetRequest.FormCode
                   && t.UserId == validateSubmitOfTrainingBudgetRequest.UserId
                   && (t.StatusId == (int)Domain.Enum.Status.InProgress || t.StatusId == (int)Domain.Enum.Status.New || t.StatusId == (int)Domain.Enum.Status.SentBack))
                .CountAsync();
            if (requestsCount >= 1)
            {
                validateSubmitOfTrainingBudgetResponse.IsValidNumberOfRequestInProgress = false;
            }
            else
                validateSubmitOfTrainingBudgetResponse.IsValidNumberOfRequestInProgress = true;

            /* check that there is 2 approved request in current year */
            DateTime startOfYear = new DateTime(DateTime.Now.Year, 1, 1);
            DateTime endOfYear = new DateTime(DateTime.Now.Year, 12, 31);
            int requestsInCurrentYearCount = await _requestRepository.Query()
                .Where(t => t.ServiceId == new Guid(validateSubmitOfTrainingBudgetRequest.ServiceId)
                && t.FormCode == validateSubmitOfTrainingBudgetRequest.FormCode
                && t.UserId == validateSubmitOfTrainingBudgetRequest.UserId
                && t.CreatedDate >= startOfYear && t.CreatedDate <= endOfYear
                && t.StatusId == (int)Domain.Enum.Status.Completed)
                .CountAsync();
            if (requestsInCurrentYearCount >= 2)
            {
                validateSubmitOfTrainingBudgetResponse.IsValidNumberOfRequestInCurrentYear = false;
            }
            else
                validateSubmitOfTrainingBudgetResponse.IsValidNumberOfRequestInCurrentYear = true;

            /* if request valid and user choose other , add new course in table TR_Course then retrieve course_Id*/
            if (validateSubmitOfTrainingBudgetResponse.IsValidNumberOfRequestInCurrentYear && validateSubmitOfTrainingBudgetResponse.IsValidNumberOfRequestInCurrentYear
                && validateSubmitOfTrainingBudgetRequest.IsOtherChoosen && validateSubmitOfTrainingBudgetRequest.CourseObject != null)
            {
                var courseId = await _courseRepository.AddNewCourse(new Entities.Entities.TR_Course
                {
                    CourseDescriptionAr = validateSubmitOfTrainingBudgetRequest.CourseObject.CourseDescription,
                    CourseDescriptionEn = validateSubmitOfTrainingBudgetRequest.CourseObject.CourseDescription,
                    LearningObjectivesAr = validateSubmitOfTrainingBudgetRequest.CourseObject.LearningObjectives,
                    LearningObjectivesEn = validateSubmitOfTrainingBudgetRequest.CourseObject.LearningObjectives,
                    Time = validateSubmitOfTrainingBudgetRequest.CourseObject.Time,
                    StartDate = DateTime.ParseExact(validateSubmitOfTrainingBudgetRequest.CourseObject.StartDate, "dd/MM/yyyy", null),
                    EndDate = DateTime.ParseExact(validateSubmitOfTrainingBudgetRequest.CourseObject.EndDate, "dd/MM/yyyy", null),
                    TotalDays = validateSubmitOfTrainingBudgetRequest.CourseObject.TotalDays,
                    CourseLanguage = validateSubmitOfTrainingBudgetRequest.CourseObject.CourseLanguage,
                    DeliveryMethodAr = validateSubmitOfTrainingBudgetRequest.CourseObject.DeliveryMethod,
                    DeliveryMethodEn = validateSubmitOfTrainingBudgetRequest.CourseObject.DeliveryMethod,
                    CourseLocation = validateSubmitOfTrainingBudgetRequest.CourseObject.CourseLocation,
                    LocationTypeAr = validateSubmitOfTrainingBudgetRequest.CourseObject.LocationType,
                    LocationTypeEn = validateSubmitOfTrainingBudgetRequest.CourseObject.LocationType,
                    VendorName = validateSubmitOfTrainingBudgetRequest.CourseObject.VendorName,
                    CourseEstimatedPrice = float.Parse(validateSubmitOfTrainingBudgetRequest.CourseObject.CourseEstimatedPrice),
                    CreatedDate = DateTime.Now,
                    CreatedBy = validateSubmitOfTrainingBudgetRequest.UserId,
                    isCustomCourse = true
                });
                validateSubmitOfTrainingBudgetResponse.CourseGUID = courseId.ToString();
            }

            return GetResponse(validateSubmitOfTrainingBudgetResponse); ;
        }

        public async Task<ServiceOutput> GetCourseList()
        {
            var respone = await _courseRepository.GetCourseList();
            return
                 GetResponse(respone);
        }

        public async Task<Guid> LinkEmployeeBudgetWithCourse(TR_CourseTrainingBudget tR_CourseTrainingBudget)
        {
            var budget = await _trainingBudgetRepository.GetEmployeeTrainingBudget(tR_CourseTrainingBudget.UserId);
            tR_CourseTrainingBudget.TrainingBudgetId = budget.Id;
            var courseTrainingRequestGuid = await _courseTrainingBudgetRepository.AddNewCourseTrainingBudget(tR_CourseTrainingBudget);
            return courseTrainingRequestGuid;
        }

        public async Task<ServiceOutput> GetApprovedRequests(string userId)
        {
            var respone = await _courseTrainingBudgetRepository.GetApprovedRequests(userId);
            ApprovedRequestsResponse approvedRequestsResponse = new ApprovedRequestsResponse();
            approvedRequestsResponse.RequestOrder = respone.Select(x => x.RequestOrder).ToList();
            return
                 GetResponse(approvedRequestsResponse);
        }

        public async Task<ServiceOutput> UpdateEmployeeRequestAndBudget(UpdateEmployeeRequestBudget updateEmployeeRequestBudget)
        {
            try
            {
                _logger.LogInformation($"-----Bpm Update Employee Budget Request Body -------- : {JsonConvert.SerializeObject(updateEmployeeRequestBudget)}");

                /* get Course Price */
                var course = await _courseRepository.GetCourseById(updateEmployeeRequestBudget.CourseId);
                if (course != null)
                {
                    bool result = await _courseTrainingBudgetRepository.UpdateRemainingBudget(course.CourseEstimatedPrice, updateEmployeeRequestBudget.TripEstimatedPrice,
                        updateEmployeeRequestBudget.TrainingBudgetId, updateEmployeeRequestBudget.UserId, updateEmployeeRequestBudget.RequestOrder, updateEmployeeRequestBudget.IsCanceled);
                    // update request status to cancelled in case of cancellation...
                    if (result && updateEmployeeRequestBudget.IsCanceled)
                    {
                        var request = await _requestRepository.GetAsync(x => x.RequestOrder == updateEmployeeRequestBudget.RequestOrder);
                        if (request != null)
                        {
                            request.StatusId = (int)Domain.Enum.Status.Cancelled;
                            request.ModifiedDate = DateTime.UtcNow;
                            await _requestRepository.UpdateAsync(request);
                            await _uow.CommitAsync();
                            // update request status to cancelled in report...
                            //var statusEntity = await _statusRepository.GetAsync(x => x.StatusCode == StatusCode.Cancelled);
                            //var root = new UpdateRequestStatusDto
                            //{
                            //    RequestOrder = request.RequestOrder,
                            //    StatusAr = statusEntity.NameAr,
                            //    StatusEn = statusEntity.NameEn,
                            //    RequesterName = request.UserId,
                            //    RequesterRoleEn = request.CreatedByJobTitleEn,
                            //    RequesterRoleAr = request.CreatedByJobTitleAr
                            //};

                            //var url = _microServicesUrls.UpdateRequest + "?reportType=" + request.Service.BusinessServiceName;

                            //_ = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, root).Result;
                            return GetResponse(true);
                        }
                        else
                            return GetResponse(false);
                    }
                    return GetResponse(result);
                }
                return GetResponse(false);
            }
            catch (Exception e)
            {
                _logger.LogError("Error At Update Employee Budget", JsonConvert.SerializeObject(e.Message));
                throw;
            }
        }

        public async Task<bool> AddTripEstimatedPrice(string coutseTrainingBudgetId,string tripEstimatedPrice)
        {
            return (await _courseTrainingBudgetRepository.AddTripEstimatedPrice(coutseTrainingBudgetId, tripEstimatedPrice));
        }
    }
}
