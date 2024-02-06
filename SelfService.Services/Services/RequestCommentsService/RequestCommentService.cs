using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SelfService.Domain.DTO.UserDetails;
using SelfService.Domain.DTOS.Common;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.BpmRepository.Dtos.ValidateTaskOwner;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Services.Common.Dtos;
using SelfService.Services.Helpers.Mq.Publishers;
using SelfService.Services.Services.DelegationsService;
using SelfService.Services.Services.RequestCommentsService.Dto;
using SelfService.Services.Services.RequestCommentsService.Dto.Bpm;
using SelfService.Services.Services.UserServices;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.Exceptions;
using Youxel.Helpers.Regex;
using Task = System.Threading.Tasks.Task;

namespace SelfService.Services.Services.RequestCommentsService
{
    public class RequestCommentService : CrudService<RequestComment, AddRequestCommentDto, RequestCommentDto>, IRequestCommentService
    {
        private readonly MicroServicesUrls _urls;
        private readonly IFileRepository _fileRepository;
        private readonly IUserCacheService _userCacheService;
        private readonly IBpmRepository _bpmRepository;
        private readonly IPublisher _publisher;
        private readonly IConfiguration _configuration;
        private readonly Language _language;
        private readonly IDelegationsService _delegationsService;
        //private readonly ILogger<RequestCommentService> _logger;
        public RequestCommentService(IServiceBaseParameter<RequestComment, Guid?> parameters, IDelegationsService delegationsService, MicroServicesUrls urls, IFileRepository fileRepository, IUserCacheService userCacheService, IPublisher publisher, IConfiguration configuration, IBpmRepository bpmRepository/*, ILogger<RequestCommentService> logger*/) : base(parameters)
        {
            _urls = urls;
            _fileRepository = fileRepository;
            _userCacheService = userCacheService;
            _publisher = publisher;
            _configuration = configuration;
            _bpmRepository = bpmRepository; 
            _delegationsService = delegationsService;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
            //_logger = logger;
        }

        #region Public Methods

        public async Task<ServiceOutput> UpdateCommentAsync(AddRequestCommentDto model, string userEmail, bool isAdmin)
        {
            if (!isAdmin && !(await ValidateUser(model.RequestId, userEmail)))
                throw new YouxelException(_language == Language.En
                                              ? "You don't have permission to retrive this request comments."
                                              : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
            //var email = ClaimData.Email + _configuration["MailDomainName"];
            var email = userEmail;
            var employee = await GetEmployeeData(email);
            var requestComment = await UnitOfWork.GetRepositoryInstance<RequestComment>().GetAsync(x => x.Id == model.Id && x.CreatedById == employee.CreatedByEmail);
            if (requestComment == null)
            {
                throw new EntityNotFoundException(model.RequestId);
            }
            requestComment.Comment = model.Comment;
            requestComment.IsPrivate = model.IsPrivate;
            requestComment.Attachments = Mapper.Map<List<AddRequestCommentAttachmentDto>, List<RequestCommentAttachment>>(model.Attachments);
            requestComment.ModifiedDate = DateTime.UtcNow;
            await UnitOfWork.GetEntityRepository<RequestComment>().UpdateAsync(requestComment);
            var affectedRows = await UnitOfWork.CommitAsync();
            return GetResponse(affectedRows > 0);
        }
        public async Task<ServiceOutput> AddCommentAsync(AddRequestCommentDto model, string userEmail, bool isAdmin)
        {
            if (!isAdmin && !(await ValidateUser(model.RequestId, userEmail.Split("@").FirstOrDefault())))
                throw new YouxelException(_language == Language.En
                                              ? "You don't have permission to retrive this request comments."
                                              : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");
            //var email = ClaimData.Email + _configuration["MailDomainName"];
            var email = userEmail;
            var employee = await GetEmployeeData(email);
            var request = await UnitOfWork.GetRepositoryInstance<Request>().GetAsync(x => x.RequestOrder == model.RequestId);
            if (request == null)
            {
                throw new EntityNotFoundException(model.RequestId);
            }
            var dto = new AddRequestCommentWithEmployeeDto()
            {
                RequestId = request.Id,
                Comment = model.Comment,
                IsPrivate = model.IsPrivate,
                Employee = employee,
                Attachments = model.Attachments
            };
            var entity = Mapper.Map<AddRequestCommentWithEmployeeDto, RequestComment>(dto);
            await Repository.AddAsync(entity);
            request.ModifiedDate = DateTime.UtcNow;
            await UnitOfWork.GetEntityRepository<Request>().UpdateAsync(request);
            var affectedRows = await UnitOfWork.CommitAsync();
            if (affectedRows > 0)
            {

                // await AddRequestCommentAttachment(model.Attachments, entity.Id);
                // if its it request then send the comment to remdy system
                var result = await GetEmployeeAssignee(request.Id, email);
                PublishCommentNotification(employee, request, result.Item1, result.Item2, dto.Comment);
                if (!string.IsNullOrEmpty(request.ItRequestId))
                {
                    //model.NewRemedy = request.CreatedDate.Year >=2022;
                    AddCommentToRemdySystemAndMq(model, employee, request);
                }
            }
            return GetResponse(true);
        }
        public async Task<ServiceOutput> AddBpmCommentAsync(AddBpmRequestCommentDto model)
        {
            //_logger.LogInformation($"Payload At Add BPM-COMMENT : {JsonConvert.SerializeObject(model)}");
            var email = model.UserName + _configuration["MailDomainName"];
            var employee = await GetEmployeeData(email);

            var request = await UnitOfWork.GetRepositoryInstance<Request>().GetAsync(x => x.ItRequestId == model.ItRequestId);
            if (request == null)
            {
                throw new EntityNotFoundException(model.ItRequestId);
            }
            var dto = new AddRequestCommentWithEmployeeDto()
            {
                RequestId = request.Id,
                Comment = model.Comment,
                IsPrivate = model.IsPrivate,
                Employee = employee,
            };
            var entity = Mapper.Map<AddRequestCommentWithEmployeeDto, RequestComment>(dto);
            entity.MessageId = model.MessageId;
            await Repository.AddAsync(entity);
            request.ModifiedDate = DateTime.UtcNow;
            await UnitOfWork.GetEntityRepository<Request>().UpdateAsync(request);
            var affectedRows = await UnitOfWork.CommitAsync();
            if (affectedRows > 0)
            {
                var result = await GetEmployeeAssignee(request.Id, email);
                await AddRequestCommentAttachment(model.Attachments, entity.Id);
                PublishCommentNotification(employee, request, result.Item1, result.Item2, dto.Comment);

                //To-Do ( send notification to request owner )
            }
            return GetResponse(true);
        }
        public async Task<ServiceOutput> GetByRequestIdAsync(string requestId,string userName,bool isAdmin)
        {
            if (!isAdmin && !(await ValidateUser(requestId, userName)))
                throw new YouxelException(_language == Language.En
                                              ? "You don't have permission to retrive this request comments."
                                              : "ليس لديك الصلاحيه لتنفيذ هذا الطلب");

            var isWhiteListed = await _bpmRepository.GetPrivateCommentsaAailabilityPerUser(userName);
            var entities = await Repository.FindAllAsync(x => x.Request.RequestOrder == requestId && (x.IsPrivate == false || x.IsPrivate == isWhiteListed ),
                include: src => src.Include(at => at.Attachments));

            var dtos = Mapper.Map<IEnumerable<RequestComment>, List<RequestCommentDto>>(entities);
            foreach (var comment in dtos)
            {

                comment.Employee.Photo = _urls.GetUserImageByMail + "?userMail=" + comment.Employee.Email;
                if (comment.Attachments.Count > 0)
                {
                    await GetAttachmentTokens(comment.Attachments);
                }
            }


            var response = new RequestCommentMessageResponse()
            {
                Comments = dtos,
                isWhiteListed = isWhiteListed
            };
            return GetResponse(response);
        }

        #endregion


        #region Private Methods

        private async Task<bool> ValidateUser(string requestId, string userName)
        {
            var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
            using (var connection = new SqlConnection(connectionString))
            {
                var sqlQuery = "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; " +
                    "SELECT * FROM [Requests] where [RequestOrder]=@requestOrder  " +
                    "SET TRANSACTION ISOLATION LEVEL READ COMMITTED; ";
                var requestTasksSqlQuery = "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; " +
                    "SELECT * FROM [Tasks] where [RequestId] =@requestId order by CreatedDate desc " +
                    "SET TRANSACTION ISOLATION LEVEL READ COMMITTED; ";
                await connection.OpenAsync();
                var entity = await connection.QueryFirstOrDefaultAsync<Request>(
                  sqlQuery, new { requestOrder = requestId },
                  commandType: CommandType.Text);
                await connection.CloseAsync();
                if (entity == null)
                    throw new EntityNotFoundException(requestId);
                if (entity.UserId?.ToLower() == userName?.ToLower())
                    return true;
                await connection.OpenAsync();
                var tasks = await connection.QueryAsync<Entities.Entities.Task>(
                  requestTasksSqlQuery, new { requestId = entity.Id },
                  commandType: CommandType.Text);
                await connection.CloseAsync();
                if (tasks == null || !tasks.Any())
                    return false;
                if (tasks.Any(a => a.TaskOnUserId?.ToLower() == userName?.ToLower()))
                    return true;
                var activeTasks = tasks.Where(a => !a.IsCompleted && a.BpmTaskId != null).ToList();
                if (activeTasks == null || !activeTasks.Any())
                    return false;
                foreach (var activeTask in activeTasks)
                {
                    var isValid = await ValidateTaskOwner(userName, activeTask.BpmTaskId);
                    if (isValid)
                        return true;
                }
            }
            return false;
        }
        private async Task<bool> ValidateTaskOwner(string userEmail, string BpmTaskId)
        {
            //Get Delegated Tasks
            var delegationsUsers = await _delegationsService.GetUsersDelegateUSerAsync(userEmail + _configuration["MailDomainName"]);
            List<string> userList = new List<string>();
            userList.Add(userEmail);
            userList.AddRange(delegationsUsers.Select(e => e.UserName));
            //Check BPM for users validity
            ValidateTaskOwnerBody input = new ValidateTaskOwnerBody()
            {
                UserEmails = userList,
                TaskId = BpmTaskId
            };
            var result = await _bpmRepository.ValidateTaskOwner(input);
            return result;
        }
        /// <summary>
        /// Add Request Comment Attachments
        /// </summary>
        /// <param name="dtos"></param>
        /// <param name="requestCommentId"></param>
        /// <returns></returns>
        private async Task AddRequestCommentAttachment(List<AddBpmRequestCommentAttachmentDto> dtos, Guid requestCommentId)
        {
            foreach (var dto in dtos)
            {
                var file = await _fileRepository.UploadFile(dto.AttachmentName, dto.AttachmentContent, dto.AttachmentExtension, Language.En);
                var entity = Mapper.Map<AddBpmRequestCommentAttachmentDto, RequestCommentAttachment>(dto);
                entity.Size = file.FileSize;
                entity.FileName = file.Name;
                entity.Extension = dto.AttachmentExtension;
                entity.FileId = file.Id;
                entity.RequestCommentId = requestCommentId;
                await UnitOfWork.GetEntityRepository<RequestCommentAttachment>().AddAsync(entity);
                await UnitOfWork.CommitAsync();
            }
        }
        /// <summary>
        /// Get Employee Data (Return Default Employee In Case Of Wrong Email From BPM) 
        /// </summary>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        private async Task<CacheEmployeeDto> GetEmployeeData(string userEmail)
        {
            CacheEmployeeDto requestEmployeeDto;
            var fullProfile = await _userCacheService.RestoreUserFromCache(userEmail, Language.En);
            // in case user not found in AD or ERP and from remedy system 
            if (fullProfile == null || fullProfile.Mail == null)
            {
                var user = Regex.GetUserId(userEmail);
                requestEmployeeDto = new CacheEmployeeDto
                {
                    BusinessGroup = "Business",
                    CreatedByDepartmentNameAr = user,
                    CreatedByDepartmentNameEn = user,
                    CreatedByEmail = userEmail,
                    CreatedByEmpId = user,
                    CreatedByEmployeeNumber = user,
                    CreatedByJobTitleAr = user,
                    CreatedByJobTitleEn = user,
                    CreatedByNameAr = user,
                    CreatedByNameEn = user,
                    CreatedByPersonId = user,
                    EmployeeCategory = user,
                    IsErpUser = false,
                    MobileNumber = user,
                    PersonId = user,
                    PersonType = user,
                    UserId = user
                };
            }
            else
            {
                requestEmployeeDto = new CacheEmployeeDto
                {
                    BusinessGroup = "Business",
                    CreatedByDepartmentNameAr = fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name,
                    CreatedByDepartmentNameEn = fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name,
                    CreatedByEmail = fullProfile?.Mail,
                    CreatedByEmpId = fullProfile?.UserProfileInfoAd?.MailNickname,
                    CreatedByEmployeeNumber = fullProfile?.EmployeeId,
                    CreatedByJobTitleAr = fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.position?.nameArabic,
                    CreatedByJobTitleEn = fullProfile?.JobTitle,
                    CreatedByNameAr = fullProfile?.GivenName,
                    CreatedByNameEn = fullProfile?.NameEn,
                    CreatedByPersonId = fullProfile?.PersonId,
                    EmployeeCategory = fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.employeeClass,
                    IsErpUser = true,
                    MobileNumber = fullProfile?.Phone,
                    PersonId = fullProfile?.PersonId,
                    PersonType = fullProfile?.UserProfileInfoAd?.UserType,
                    UserId = fullProfile?.UserProfileInfoAd?.MailNickname,
                    CreatedByEmpDomain = fullProfile?.Domain
                };
            }

            return requestEmployeeDto;
        }
        /// <summary>
        /// Get Attachments Tokens
        /// </summary>
        /// <param name="attachments"></param>
        /// <returns></returns>
        private async Task GetAttachmentTokens(List<RequestCommentAttachmentDto> attachments)
        {
            var ids = attachments.Select(x => x.FileId ?? Guid.Empty).ToList();
            var tokens = await _fileRepository.GetTokens(ids);
            attachments.ForEach(e =>
            {
                var token = tokens.First(x => x.Id == e.FileId);
                e.Url = _urls.DownloadFile + "/" + e.FileId + "?token=" + token.Token;
            });
        }
        /// <summary>
        /// Get Employees Assigned dOn Task
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        private async Task<(List<string>, string)> GetEmployeeAssignee(Guid requestId, string userEmail)
        {
            var nonCompletedTask = await UnitOfWork.GetRepositoryInstance<Entities.Entities.Task>()
                  .FirstOrDefaultAsync(x => x.RequestId == requestId && x.IsCompleted == false);
            var emails = new List<string>();
            if (nonCompletedTask != null)
            {
               var  response = await _bpmRepository.GetTaskAssignee(nonCompletedTask.BpmTaskId, Language.En, userEmail);
                emails = response.Emails;
                return (emails, nonCompletedTask.BpmTaskId);
            }
            return (emails, string.Empty);
        }

        /// <summary>
        /// Add Comment To Remedy System
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="employee"></param>
        /// <param name="entity"></param>
        private void AddCommentToRemdySystemAndMq(AddRequestCommentDto dto, CacheEmployeeDto employee, Request entity)
        {
            PublishCommentMessage(dto, employee, entity);
        }
        /// <summary>
        /// Publish Message To Remedy System
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="employee"></param>
        /// <param name="entity"></param>
        private void PublishCommentMessage(AddRequestCommentDto dto, CacheEmployeeDto employee, Request entity)
        {
            // send comment to bpm
            var filter = new KeyValue
            {
                Key = "RequestCommentFilter",
                Value = "RequestCommentMessage"
            };
            var message = new RequestCommentMessageDto
            {
                ItRequestId = entity.ItRequestId,
                RequestId = dto.RequestId,
                Comment = dto.Comment,
                UserName = employee.CreatedByEmail,
                //NewRemedy = dto.NewRemedy ?? false,
                FileIds = dto.Attachments.Select(x => x.FileId).ToList()
            };
            var queueName = _configuration["MqQueues:CommentsQueue"];
            Task.Run(() => _publisher.Publish(message, queueName, filter));
        }

        /// <summary>
        /// Publish To Notification MQ 
        /// </summary>
        /// <param name="employee"></param>
        /// <param name="entity"></param>
        /// <param name="emails"></param>
        /// <param name="bpmTaskId"></param>
        private void PublishCommentNotification(CacheEmployeeDto employee, Request entity, List<string> emails, string bpmTaskId, string comment)
        {
            // remove commenter email from sending list
            if (employee.CreatedByEmail == entity.CreatedByEmail)
            {
                emails.Remove(employee.CreatedByEmail);
            }
            else
            {
                emails.Add(entity.CreatedByEmail);
            }

            emails.Remove(employee.CreatedByEmail);

            // send comment to bpm
            var filter = new KeyValue
            {
                Key = "NotificationFilter",
                Value = "NotificationMessage"
            };
            var payload = new CommentMessagePayloadDto
            {
                UserEmail = emails,
                CommenterNameEn = employee.CreatedByNameEn,
                CommenterNameAr = employee.CreatedByNameAr,
                RequestOrder = entity.RequestOrder,
                TaskId = bpmTaskId,
                Comment = comment
            };
            var message = new NotificationMessageDto
            {
                EventCode = _configuration["EventCodes:AddingComment"],
                Payload = payload
            };
            var queueName = _configuration["MqQueues:NotificationQueue"];
            Task.Run(() => _publisher.Publish(message, queueName, filter));
        }

        #endregion

    }
}
