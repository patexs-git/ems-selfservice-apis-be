using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.BitrixIntegrationRepository.Dto
{
    public class GetTaskDetailsResponse
    {
        public ServiceOutput serviceOutput { get; set; }
        public TaskDetailsData taskDetailsData { get; set; }
    }
    public class Actions
    {
        public bool accept { get; set; }
        public bool decline { get; set; }
        public bool complete { get; set; }
        public bool approve { get; set; }
        public bool disapprove { get; set; }
        public bool start { get; set; }
        public bool pause { get; set; }
        public bool @delegate { get; set; }
        public bool remove { get; set; }
        public bool edit { get; set; }
        public bool defer { get; set; }
        public bool renew { get; set; }
        public bool create { get; set; }
        public bool changeDeadline { get; set; }
        public bool checklistAddItems { get; set; }
        public bool addFavorite { get; set; }
        public bool deleteFavorite { get; set; }
        public bool rate { get; set; }

        [JsonProperty("edit.originator")]
        public bool editoriginator { get; set; }

        [JsonProperty("checklist.reorder")]
        public bool checklistreorder { get; set; }

        [JsonProperty("elapsedtime.add")]
        public bool elapsedtimeadd { get; set; }

        [JsonProperty("dayplan.timer.toggle")]
        public bool dayplantimertoggle { get; set; }

        [JsonProperty("edit.plan")]
        public bool editplan { get; set; }

        [JsonProperty("checklist.add")]
        public bool checklistadd { get; set; }

        [JsonProperty("favorite.add")]
        public bool favoriteadd { get; set; }

        [JsonProperty("favorite.delete")]
        public bool favoritedelete { get; set; }
    }

    public class History
    {
        public string actionBy { get; set; }
        public string date { get; set; }
        public string actionType { get; set; }
    }

    public class Result
    {
        public TaskDetails task { get; set; }
    }

    public class TaskDetails
    {
        public string taskID { get; set; }
        public string createdBy { get; set; }
        public DateTime? createdOn { get; set; }
        public string taskDetails { get; set; }
        public string taskName { get; set; }
        public string description { get; set; }
        public string responsiblePerson { get; set; }
        public string status { get; set; }
        public string project { get; set; }
        public string workGroup { get; set; }
        public DateTime? startDate { get; set; }
        public DateTime? endDate { get; set; }
        public string priority { get; set; }
        public Actions actions { get; set; }
        public List<EmployeeWithPosition> observers { get; set; }
        public List<EmployeeWithPosition> participants { get; set; }
        public List<History> history { get; set; }
    }

    public class TaskDetailsData
    {
        public Result result { get; set; }
    }

    public class EmployeeWithPosition
    {
        public string name { get; set; }
        public string WorkPosition { get; set; }
    }
}
