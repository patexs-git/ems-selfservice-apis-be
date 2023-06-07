using System;
using System.Collections.Generic;
using System.Text;
using Youxel.BaseServices.Models;

namespace SelfService.Integration.Repositories.BitrixIntegrationRepository.Dto
{
    public class GetTasksListResponse
    {
        public ServiceOutput serviceOutput { get; set; }
        public TasksData tasksData { get; set; }
    }

    public class ServiceOutput
    {
        public string Status { get; set; }
        public string XGlobalTransactionID { get; set; }
    }

    public class Task
    {
        public string taskName { get; set; }
        public string taskID { get; set; }
        public string lastUpdatedBy { get; set; }
        public DateTime lastUpdateDate { get; set; }
        public DateTime deadlineDate { get; set; }
        public DateTime createdOn { get; set; }
        public string lastAction { get; set; }
        public string createdBy { get; set; }
        public string status { get; set; }
    }

    public class TasksData
    {
        public List<Task> tasks { get; set; }
    }


}
