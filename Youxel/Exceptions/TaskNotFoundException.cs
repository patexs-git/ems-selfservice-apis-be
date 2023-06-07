using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Exceptions
{
    public class TaskNotFoundException :YouxelException
    {
        public TaskNotFoundException(string taskId) : base($"Task with Id: {taskId} is not found ")
        {

        }

        public TaskNotFoundException(string taskId, Exception innerException) : base($"Task with Id: {taskId} is not found ", innerException)
        {

        }
    }
}
