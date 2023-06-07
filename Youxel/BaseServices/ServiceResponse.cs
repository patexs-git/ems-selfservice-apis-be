using System;
using System.Collections.Generic;
using System.Text;
using Youxel.BaseServices.Models;

namespace Youxel.BaseServices
{
    public class ServiceResponse
    {
        protected ServiceOutput GetResponse(object data, string messageCode = null , bool success = false)
        {
            return new ServiceOutput { Result = new Result { Data = data }, MessageCode = messageCode , Success = success };
        }

        protected  ServiceOutput GetPaginatedResponse(object data, int totalCount, int pagesCount, string messageCode = null , bool success = false)
        {
            return new ServiceOutput { Result = new PaginationResult { Data = data, PagesCount = pagesCount, TotalCount = totalCount }, MessageCode = messageCode , Success = success };
        }
    }
}
