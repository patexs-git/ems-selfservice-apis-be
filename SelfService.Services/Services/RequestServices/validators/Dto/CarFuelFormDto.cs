using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using SelfService.Services.Services.RequestServices.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators.Dto
{

    public class CarFuelFormDto
    {
        public string employeeName { get; set; }
        public string jobId { get; set; }
        public string department { get; set; }
        public string jobTitle { get; set; }
        public string location { get; set; }
        public DropDownDto subService { get; set; }
        public List<ItemsTable> itemsTable { get; set; }
        public DateTime startDate { get; set; }
        public string amountForEach { get; set; }
        public string amount { get; set; }
        public Attachments attachments2 { get; set; }
        public Attachments attachments3 { get; set; }
        public string Justifications { get; set; }    }
    public class ItemsTable
    {
        public string vehicleRegistrationPlate_from_control { get; set; }
    }


}
