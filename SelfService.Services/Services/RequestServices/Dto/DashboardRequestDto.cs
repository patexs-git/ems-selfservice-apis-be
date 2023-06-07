using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;



namespace SelfService.Services.Services.RequestServices.Dto
{
    public class DashboardRequestDto : BaseEntity<int>
    {
        public int Count { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
    }
}