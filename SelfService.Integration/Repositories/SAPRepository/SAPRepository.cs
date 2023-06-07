using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using RestSharp;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.BpmDto.Request.RequestDtos;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.SAPRepository.Dto;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;
using Youxel.Exceptions;
using ServiceStack;
using System.Collections;

namespace SelfService.Integration.Repositories.SAPRepository
{
    public class SAPRepository : ServiceResponse, ISAPRepository
    {
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _uow;
        private readonly IRepository<Entities.Entities.RfpDetail> _RfpDetailRepository;
        private readonly IRepository<Entities.Entities.PrDetail> _prDetailRepository;
        private readonly IRepository<Entities.Entities.PoDetail> _poDetailRepository;
        private readonly IIRequestRepository _requestRepository;
        private readonly MicroServicesUrls _microServicesUrls;

        public SAPRepository(IRestSharpContainer restSharpContainer, IConfiguration configuration, IUnitOfWork uow,
            IRepository<Entities.Entities.RfpDetail> rfpDetailsRepository, IRepository<Entities.Entities.PrDetail> prDetailsRepository, IRepository<Entities.Entities.PoDetail> popDetailsRepository,
            IIRequestRepository requestRepository, MicroServicesUrls microServicesUrls)
        {
            _uow = uow;
            _restSharpContainer = restSharpContainer;
            _configuration = configuration;
            _RfpDetailRepository = rfpDetailsRepository;
            _prDetailRepository = prDetailsRepository;
            _poDetailRepository = popDetailsRepository;
            _requestRepository = requestRepository;
            _microServicesUrls = microServicesUrls;
        }

        public async Task<ServiceOutput> GetRFPMaterial()
        {
            var url = _configuration["SAPUrls:RFPMaterial"];
            var result = await _restSharpContainer.SendRequest<SAPLookupDto>(url, Method.GET, null, null, GetZatcaHeaders());
            if (result?.Data != null)
                return GetResponse(result.Data);
            return GetResponse(null);
        }
        public async Task<ServiceOutput> GetRFPDocumentTypes()
        {
            var url = _configuration["SAPUrls:RFPDocumentTypes"];
            var result = await _restSharpContainer.SendRequest<SAPLookupDto>(url, Method.GET, null, null, GetZatcaHeaders());
            if (result?.Data != null)
                return GetResponse(result.Data);
            return GetResponse(null);
        }
        public async Task<ServiceOutput> GetRFPUnitMeasures()
        {
            var url = _configuration["SAPUrls:RFPUnitMeasures"];
            var result = await _restSharpContainer.SendRequest<SAPLookupDto>(url, Method.GET, null, null, GetZatcaHeaders());
            if (result?.Data != null)
                return GetResponse(result.Data);
            return GetResponse(null);
        }
        public async Task<ServiceOutput> GetRFPPurchase()
        {
            var url = _configuration["SAPUrls:RFPPurchase"];
            var result = await _restSharpContainer.SendRequest<PurchaseLookupDto>(url, Method.GET, null, null, GetZatcaHeaders());
            var resultReturned = new ArrayList();
            if (result?.Data != null)
            {
                for (int i=0;i< result?.Data.Count; i++)
                {
                    if (result?.Data[i].Group.ToLower() == "sf1")
                    {
                        resultReturned.Add(result?.Data[i]);
                    }
                }

                return GetResponse(resultReturned);
            }
            
            return GetResponse(null);
        }
        public async Task<ServiceOutput> GetPurchaseOrderDetails(string Id)
        {
            var url = _configuration["SAPUrls:PurchaseOrderDetails"].Replace("{PONumber}", Id);
            var result = await _restSharpContainer.SendRequest<PODetailsDto>(url, Method.GET, null, null, GetZatcaHeaders());
            if (result?.Data != null)
                return GetResponse(result.Data);
            return GetResponse(null);
        }
        public async Task<ServiceOutput> GetPurchaseRequestDetails(string Id)
        {
            var url = _configuration["SAPUrls:PurchaseRequestDetails"].Replace("{PRNumber}", Id);
            var result = await _restSharpContainer.SendRequest<PRDetailsDto>(url, Method.GET, null, null, GetZatcaHeaders());
            if (result?.Data != null)
                return GetResponse(result.Data);
            return GetResponse(null);
        }

        public async Task<ServiceOutput> SetRfpPrNumber(PrNumebrInitiate dto)
        {
            var row = 1;
            if (dto.Step == "RFP")
            {
                await _RfpDetailRepository.AddAsync(new RfpDetail()
                {
                    RfpNumber = dto.RFPNumber,
                    PrNumber = dto.PRNumber,
                    Amount = dto.Amount,
                    CreationDate = dto.CreationDate
                });
                //row = await _uow.CommitAsync();

                var request = await _requestRepository.GetAsync(x => x.RequestOrder == dto.RFPNumber);
                if (request == null) throw new EntityNotFoundException(dto.RFPNumber);
                var requestSubmittedForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                    .GetAsync(x => x.RequestId == request.Id) ?? new RequestSubmittedForms();
                requestSubmittedForm.RequestId = request.Id;
                var ad = new List<Object>();

                if (requestSubmittedForm.SubmittedRowDataJson is null)
                {

                    var values = new List<dynamic>
                    {
                        new
                        {
                            name=  "Purchase_Requisition_Number",
                            value = new List<dynamic> { dto.PRNumber },
                            type = "textbox",
                            label = "RFP_ADDITIONAL.Purchase_Requisition_Number"
                        },
                        new
                        {
                            name=  "Purchase_Requisition_amount",
                            value = new List<dynamic> { dto.Amount },
                            type = "textbox",
                            label = "RFP_ADDITIONAL.Purchase_Requisition_amount"
                        },
                        new
                        {
                            name=  "Creation_Date",
                            value = new List<dynamic> { dto.CreationDate.ToString("dd/MM/yyyy") },
                            type = "datepicker",
                            label = "RFP_ADDITIONAL.Creation_Date"
                        },
                        new
                        {
                            name=  "Attachment",
                            value = new List<dynamic> { },
                            type = "fileupload",
                            label = "RFP_ADDITIONAL.Attachment"
                        }
                };

                    ad.Add(new
                    {
                        name = "oldRFPInitiation",
                        type = "customComponent",
                        id = "oldDataView",
                        multipleValue = String.Empty,
                        serviceType = "RFPInitiation",
                        value = new List<Object> { },
                        index = 0
                    });

                    ad.Add(new
                    {
                        name = "newRFPInitiation",
                        type = "customComponent",
                        id = "updatedDataView",
                        multipleValue = String.Empty,
                        serviceType = "RFPInitiation",
                        value = values
                    });
                    requestSubmittedForm.SubmittedRowDataJson = JsonConvert.SerializeObject(ad);
                }

                request.ModifiedDate = DateTime.UtcNow;
                request.AdditionalFormVersion = 1;
                request.AdditionalFormCode = "RFPInitiationAdditionalForm";
                request.SubmittedForm = requestSubmittedForm;
                await _requestRepository.UpdateAsync(request);
                var affectedRows = await _uow.CommitAsync();
                return GetResponse(request.SubmittedRowDataJson);
            }

            else if (dto.Step == "PR")
            {
                var rfp = await _RfpDetailRepository.GetAsync(x => x.RfpNumber == dto.RFPNumber);
                await _prDetailRepository.AddAsync(new PrDetail()
                {
                    RfpNumber = dto.RFPNumber,
                    PrNumber = dto.PRNumber,
                    PrRequestNumber = dto.PRRequestNumber,
                    //ProjectCode = dto.ProjectCode,
                    RfpId = rfp.Id,
                    CreationDate = DateTime.UtcNow
                });
                await _uow.CommitAsync();

                return GetResponse(true);
            }

            else if (dto.Step == "PO")
            {

                var rfp = await _RfpDetailRepository.GetAsync(x => x.RfpNumber == dto.RFPNumber);
                await _poDetailRepository.AddAsync(new PoDetail()
                {
                    RfpNumber = dto.RFPNumber,
                    PoNumber = dto.PONumber,
                    PoRequestNumber = dto.PORequestNumber,
                    //ProjectCode = dto.ProjectCode,
                    RfpId = rfp.Id,
                    CreationDate = DateTime.UtcNow
                });

                var request = await _requestRepository.GetAsync(x => x.RequestOrder == dto.RFPNumber);
                if (request == null) throw new EntityNotFoundException(dto.RFPNumber);
                var requestSubmittedForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                    .GetAsync(x => x.RequestId == request.Id) ?? new RequestSubmittedForms();
                requestSubmittedForm.RequestId = request.Id;
                var ad = new List<Object>();

                var additionalData = JsonConvert.DeserializeObject<List<InitiateRequestDto>>(requestSubmittedForm.SubmittedRowDataJson);
                additionalData[1].value.Add(new
                {
                    name = "PO_Number",
                    value = new List<dynamic> { dto.PONumber },
                    type = "textbox",
                    label = "RFP_ADDITIONAL.Purchase_Order_ADDITIONAL.PO_Number"
                });
                additionalData[1].value.Add(new
                {
                    name = "Vendor",
                    value = new List<dynamic> { dto.Vendor },
                    type = "textbox",
                    label = "RFP_ADDITIONAL.Purchase_Order_ADDITIONAL.Vendor"
                });

                additionalData[1].value.Add(new
                {
                    name = "Total_price_IncTAX",
                    value = new List<dynamic> { dto.NetValue },
                    type = "textbox",
                    label = "RFP_ADDITIONAL.Purchase_Order_ADDITIONAL.Total_price_IncTAX"
                });

                additionalData[1].value.Add(new
                {
                    name = "Purchase_OrderFileUrlCtrl",
                    value = new List<dynamic> {  },
                    type = "textbox",
                    label = "RFP_ADDITIONAL.FileUrlCtrl"
                });

                additionalData[1].value.Add(new
                {
                    name = "ButtonPO",
                    type = "button",
                    label = "RFP_ADDITIONAL.ButtonPO"
                });
                additionalData[1].value.Add(new
                {
                    name = "AttachmentNum4",
                    value = new List<dynamic> { },
                    type = "fileupload",
                    label = "RFP_ADDITIONAL.Attachment"
                });
                requestSubmittedForm.SubmittedRowDataJson = JsonConvert.SerializeObject(additionalData);

                request.ModifiedDate = DateTime.UtcNow;
                request.AdditionalFormVersion = 1;
                request.AdditionalFormCode = "RFPInitiationAdditionalForm";
                request.SubmittedForm = requestSubmittedForm;
                await _requestRepository.UpdateAsync(request);
                var affectedRows = await _uow.CommitAsync();
                await _uow.CommitAsync();

                return GetResponse("success");
            }

            else
            {
                var request = await _requestRepository.GetAsync(x => x.RequestOrder == dto.RFPNumber);
                if (request == null) throw new EntityNotFoundException(dto.RFPNumber);
                var requestSubmittedForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                    .GetAsync(x => x.RequestId == request.Id) ?? new RequestSubmittedForms();
                requestSubmittedForm.RequestId = request.Id;
                var ad = new List<Object>();

               

                    var additionalData = JsonConvert.DeserializeObject<List<InitiateRequestDto>>(requestSubmittedForm.SubmittedRowDataJson);
                    if (dto.Step == "PR_WithAction")
                        additionalData[1].value.Add(new
                        {
                            name = "First_checkbox_declaration",
                            value = new List<dynamic> { true },
                            type = "checkbox",
                            label = "RFP_ADDITIONAL.First_checkbox_declaration"
                        });

                    if (dto.Step == "PO_WithAction")
                        additionalData[1].value.Add(new
                        {
                            name = "Second_checkbox_declaration",
                            value = new List<dynamic> { true },
                            type = "checkbox",
                            label = "RFP_ADDITIONAL.First_checkbox_declaration"
                        });
                    requestSubmittedForm.SubmittedRowDataJson = JsonConvert.SerializeObject(additionalData);



                request.ModifiedDate = DateTime.UtcNow;
                request.AdditionalFormVersion = 1;
                request.AdditionalFormCode = "RFPInitiationAdditionalForm";
                request.SubmittedForm = requestSubmittedForm;
                await _requestRepository.UpdateAsync(request);
                var affectedRows = await _uow.CommitAsync();

               
                //var addForm = await _uow.GetEntityRepository<RequestSubmittedForms>()
                //    .GetAsync(a => a.RequestId == request.Id);

                //if (request.FormCode == "RFPInitiationForm")
                //{
                //    var res = JsonConvert.DeserializeObject<InitiateRequestDto[]>(requestSubmittedForm.SubmittedRowDataJson);
                //    var deserilized = PrepareForm(JsonConvert.DeserializeObject<InitiateRequestDto[]>(JsonConvert.SerializeObject(res[1].value)));


                //    var url = _microServicesUrls.SetAdditionalFormData + "/" + "RFPInitiation" + "/" + dto.PRNumber;

                //    var requestDetails = _restSharpContainer.SendBasicRequest<GenericGlobalResponse<bool>>(url, Method.PUT, deserilized).Result;
                //}

                return GetResponse(request.SubmittedRowDataJson);
            }
        }

        public async Task<ServiceOutput> GetRfpRequestNumber(string prNumber)
        {
            var rfp = await _RfpDetailRepository.GetAsync(x => x.PrNumber == prNumber);
            if (rfp != null)
                return GetResponse(rfp.RfpNumber);
            else
            {
                var rfpFrompr = await _prDetailRepository.GetAsync(x => x.PrNumber == prNumber);
                if (rfpFrompr != null)
                    return GetResponse(rfpFrompr.Rfp);
            }
            return GetResponse(null);
        }

        public async Task<ServiceOutput> GetPRPORequestNumber(GetPRPORequestNumberRequest getPRPORequestNumber)
        {
            if (getPRPORequestNumber.RequestOrderType.ToLower() == "pr")
            {
                var purchaseRequisition = await _prDetailRepository.GetAllAsync(x => x.PrNumber == getPRPORequestNumber.PRPONumber);
                if (!purchaseRequisition.Any())
                    return GetResponse(null);
                return GetResponse(purchaseRequisition.OrderBy(c => c.CreationDate).LastOrDefault().PrRequestNumber);
                
            }
            else if (getPRPORequestNumber.RequestOrderType.ToLower() == "po")
            {
                var purchaseOrder = await _poDetailRepository.GetAllAsync(x => x.PoNumber == getPRPORequestNumber.PRPONumber);
                if (!purchaseOrder.Any())
                    return GetResponse(null);
                return GetResponse(purchaseOrder.OrderBy(c => c.CreationDate).LastOrDefault().PoRequestNumber);
            }
            return GetResponse(null);
        }

        public async Task<ServiceOutput> SubmitRFPPurchaseRequest(CreatePRDto dto)
        {
            var RFP = await _RfpDetailRepository.GetAsync(x => x.PrNumber == dto.PRNumber);
            if (RFP == null)
                throw new BusinessException("ERR_Internal_031" + dto.PRNumber);

            return GetResponse("PRRFP-1000");
        }
        private Dictionary<string, string> GetZatcaHeaders()
        {
            return
                new Dictionary<string, string>
                {
                    {_configuration["GAZTERPHeaders:X-ZATCA-Client-Id-Header"], _configuration["GAZTERPHeaders:X-ZATCA-Client-Id"]}
                    ,
                    {_configuration["GAZTERPHeaders:X-ZATCA-Client-Secret-Header"], _configuration["GAZTERPHeaders:X-ZATCA-Client-Secret"]}
                };

        }

        private object PrepareForm(IEnumerable<InitiateRequestDto> payload, string userEmail = null)
        {
            var formDtos = payload.Select(x => new FormDto
            {
                Name = x.name,
                Values = x.value,
                MultipleValue = x.multipleValue
            }).ToList();
            dynamic formDto = new ExpandoObject();
            var dictionary = (IDictionary<string, dynamic>)formDto;
            foreach (var item in formDtos.Where(item => item.Values != null))
            {
                if (item.Values.Count() == 1 && item.Name != "attachments" && item.MultipleValue != true)
                {
                    dictionary.Add(item.Name, item.Values.First());
                }
                //if is single value and value is optional => ""
                else if (!item.Values.Any() && item.MultipleValue != true)
                {
                    dictionary.Add(item.Name, "");
                }
                // for custom form multiple values
                else if (item.MultipleValue == true)
                {
                    dictionary.Add(item.Name, item.Values);
                }
                else
                {
                    dictionary.Add(item.Name, item.Values);
                }
            }
            if (!string.IsNullOrEmpty(userEmail))
                dictionary.Add("submituser", userEmail);

            dynamic obj = dictionary;
            return obj;
        }



    }

    public class Payload
    {
        public string name { get; set; }
        public string type { get; set; }
        public string id { get; set; }
        public object multipleValue { get; set; }
        public string serviceType { get; set; }
        public List<dynamic> value { get; set; }
        public int index { get; set; }
    }

    public class AdditionalData
    {
        public List<Payload> payload { get; set; }
    }

    public class Value
    {
        public string name { get; set; }
        public List<dynamic> value { get; set; }
        public string type { get; set; }
        public string label { get; set; }
    }
}
