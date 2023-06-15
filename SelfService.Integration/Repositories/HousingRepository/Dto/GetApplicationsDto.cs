using SelfService.Integration.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.HousingRepository.Dto
{
    public class Status
    {
        public string Code { get; set; }
        public string Description { get; set; }
    }

    public class ProviderErrorDetails
    {
        public string Message { get; set; }
        public string Status { get; set; }
        public string Key { get; set; }
    }

    public class MoreInformation
    {
        public ProviderErrorDetails ProviderErrorDetails { get; set; }
        public object Errors { get; set; }
    }

    public class Header
    {
        public string RequestID { get; set; }
        public Status Status { get; set; }
        public MoreInformation MoreInformation { get; set; }
    }

    public class GetEmployeePerformanceEvaluationInformationDto
    {
        public Header Header { get; set; }
        public List<Result> Data { get; set; }
    }
    public class GetEmployeeDisciplinarySanctionsInformation
    {
        public Header Header { get; set; }
        public List<ViolationData> Data { get; set; }
    }
    public class ViolationData
    {
        public string externalCode { get; set; }
        public string comment { get; set; }
        public string effectiveStartDate { get; set; }
        public string violationDate { get; set; }
    }

    public class Result
    {
        public string rating { get; set; }
        public string label { get; set; }
        public string endDate { get; set; }
        public string startDate { get; set; }
    }
}
