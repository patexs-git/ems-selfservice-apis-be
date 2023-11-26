using ClosedXML.Excel;
using Dapper;
using Microsoft.Data.SqlClient; 
using Microsoft.Extensions.Configuration; 
using SelfService.Domain.Dto;
using SelfService.Domain.DTO.Audit;
using SelfService.Domain.Enum; 
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models; 


namespace SelfService.Services.Services.AuditService
{
    public class AuditReportService : ServiceResponse, IAuditReportService
    {

        private readonly string connectionString;
        public AuditReportService(IConfiguration configuration)
        {

            connectionString = configuration["LoggingDbConnectionString"];
        }

        public async Task<ServiceOutput> GetEventTypesAsync(AuditTable service, string Controller)
        {
            var query = @"EXEC [dbo].[EventTypeDDL] @controller = N'" + Controller + "', @table = " + (int)service; 
            var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            var events = await connection.QueryAsync<string>(query);
            await connection.CloseAsync(); 
            return GetResponse(events.Where(a=> !string.IsNullOrEmpty(a)).ToList());
        }
        public async Task<ServiceOutput> GetControllsAsync(AuditTable service)
        {
            var query = @"EXEC [dbo].[ControllerDDL]  @table = " + (int)service;
            var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            var controllers = await connection.QueryAsync<string>(query);
            await connection.CloseAsync(); 
            return GetResponse(controllers.Where(a => !string.IsNullOrEmpty(a)).ToList());
        }
        public async Task<ServiceOutput> GetActionsAsync(AuditTable service, string Controller)
        {
            var query = @"EXEC	[dbo].[ActionDDL] @controller = N'" + Controller + "', @table = " + (int)service; 
            var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            var actions = await connection.QueryAsync<string>(query);
            await connection.CloseAsync(); 
            return GetResponse(actions.Where(a => !string.IsNullOrEmpty(a)).ToList());
        }
        public async Task<ServiceOutput> View(AuditTable service, string eventId)
        {
            var query = @"
                    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                    SELECT [JsonData]  FROM " + service.ToString() + @"
                        where [EventId] = '" + eventId + @"';
                    SET TRANSACTION ISOLATION LEVEL READ COMMITTED;
                ";
            var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            var jsonData = await connection.QueryFirstOrDefaultAsync<string>(query);
            await connection.CloseAsync(); 
            return GetResponse(jsonData);
        }

        public async Task<ServiceOutput> SearchAsync(BaseParam<AuditFilter> filter)
        {
            if(filter == null || filter.Filter == null)
                return GetResponse(false, "filter can not be empty", false);
            var limit = filter.PageSize;
            var offset = --filter.PageNumber * filter.PageSize;
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {

                    var parameters = new DynamicParameters();
                    parameters.Add("@page", offset);
                    parameters.Add("@limit", limit);
                    parameters.Add("@action", filter.Filter.ActionName);
                    parameters.Add("@controll", filter.Filter.ControllerName);
                    parameters.Add("@eventType", filter.Filter.EventType);
                    parameters.Add("@query", "%"+filter.Filter.Query+"%");
                    parameters.Add("@responseStatusCode", filter.Filter.ResponseStatusCode);
                    parameters.Add("@fromDate", filter.Filter.From);
                    parameters.Add("@toDate", filter.Filter.To);
                    parameters.Add("@idFrom", filter.Filter.IdFrom);
                    parameters.Add("@idTo", filter.Filter.IdTo);

                    await connection.OpenAsync();
                    var sqlQuery = GenerateSqlQuery(filter);
                    var query = await connection.QueryAsync<AuditDto>(
                        sqlQuery, parameters,
                        commandType: CommandType.Text);

                    var sqlQueryCount = GenerateSqlCountQuery(filter);
                    var countQuery = await connection.QueryFirstOrDefaultAsync<int>(
                       sqlQueryCount, parameters,
                       commandType: CommandType.Text);
                    await connection.CloseAsync();
                  
                    return GetPaginatedResponse(query.ToList(), countQuery, Convert.ToInt32(Math.Ceiling((double)countQuery / limit)));
                }
            }
            catch (Exception ex)
            {
                return GetResponse(false,ex.Message,false);             
            }
        }


        private string GenerateSqlCountQuery(BaseParam<AuditFilter> filter)
        {
            var sqlBuilder = new StringBuilder();

            sqlBuilder.AppendLine("SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;");
            sqlBuilder.AppendLine($"SELECT COUNT([EventId]) FROM {filter.Filter.Service.ToString()}");
            sqlBuilder.AppendLine(" WHERE");
            sqlBuilder.AppendLine(" ((@idFrom IS NULL OR @idFrom = '') OR ([EventId] >= @idFrom))");
            sqlBuilder.AppendLine(" AND ((@idTo IS NULL OR @idTo = '') OR ([EventId] <= @idTo))");
            sqlBuilder.AppendLine(" AND ((@action IS NULL OR @action = '') OR [ActionName] = @action)");
            sqlBuilder.AppendLine(" AND ((@controll IS NULL OR @controll = '') OR [ControllerName] = @controll)");
            sqlBuilder.AppendLine(" AND ((@eventType IS NULL OR @eventType = '')OR [EventType] = @eventType)");
            sqlBuilder.AppendLine(" AND ((@responseStatusCode IS NULL OR @responseStatusCode = '') OR [ResponseStatusCode] = @responseStatusCode)");
            sqlBuilder.AppendLine(" AND ((@fromDate IS NULL OR @fromDate = '') OR ([InsertedDate] >= @fromDate))");
            sqlBuilder.AppendLine(" AND ((@toDate IS NULL OR @toDate = '') OR ([InsertedDate] <= @toDate))");

            if (!string.IsNullOrEmpty(filter.Filter.Query))
                sqlBuilder.AppendLine(" AND CONTAINS([JsonData], @query) ");

            sqlBuilder.AppendLine(" SET TRANSACTION ISOLATION LEVEL READ COMMITTED;");

            return sqlBuilder.ToString();
        }

        //private string generateSqlCountQuery(BaseParam<AuditFilter> filter)
        //{
        //    var sqlQuery = $@"
        //                SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
        //                SELECT Count([EventId]) From " + filter.Filter.Service.ToString() + @" 
        //                    WHERE
        //                     ((@idFrom IS NULL OR @idFrom ='') OR ([EventId] >= @idFrom))
        //                 AND ((@idTo IS NULL OR @idTo ='') OR ([EventId] <= @idTo))
        //                    AND ((@action IS NULL OR @action = '') OR [ActionName] = @action)
        //                    AND ((@controll IS NULL OR @controll = '' ) OR [ControllerName] = @controll)
        //                    AND ((@eventType IS NULL OR @eventType = '' ) OR [EventType] = @eventType)  
        //                    AND ((@responseStatusCode IS NULL OR @responseStatusCode = '' ) OR [ResponseStatusCode] = @responseStatusCode) 
        //                 AND ((@fromDate IS NULL OR @fromDate ='') OR ([InsertedDate] >= @fromDate))
        //                 AND ((@toDate IS NULL OR @toDate ='') OR ([InsertedDate] <= @toDate))";

        //    if (!string.IsNullOrEmpty(filter.Filter.Query))
        //        sqlQuery += "AND CONTAINS([JsonData],@query);  ";

        //    sqlQuery += "SET TRANSACTION ISOLATION LEVEL READ COMMITTED;";

        //    return sqlQuery;
        //}
        //private string generateSqlQuery(BaseParam<AuditFilter> filter)
        //{
        //    var sqlQuery = $@"
        //                SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
        //                SELECT [EventId]
        //                   ,[InsertedDate]
        //                   ,[LastUpdatedDate] 
        //                   ,[EventType]
        //                   ,[ActionName]
        //                   ,[ControllerName]
        //                   ,[ResponseStatusCode]
        //                   ,[Duration] From " + filter.Filter.Service.ToString() + @" 
        //                    WHERE   
        //                     ((@idFrom IS NULL OR @idFrom ='') OR ([EventId] >= @idFrom))
        //                 AND ((@idTo IS NULL OR @idTo ='') OR ([EventId] <= @idTo))
        //                    AND ((@action IS NULL OR @action = '') OR [ActionName] = @action)
        //                    AND ((@controll IS NULL OR @controll = '' ) OR [ControllerName] = @controll)
        //                    AND ((@eventType IS NULL OR @eventType = '' ) OR [EventType] = @eventType)
        //                    AND ((@responseStatusCode IS NULL OR @responseStatusCode = '' ) OR [ResponseStatusCode] = @responseStatusCode) 
        //                 AND ((@fromDate IS NULL OR @fromDate ='') OR ([InsertedDate] >= @fromDate))
        //                 AND ((@toDate IS NULL OR @toDate ='') OR ([InsertedDate] <= @toDate)) ";

        //    if (!string.IsNullOrEmpty(filter.Filter.Query))
        //        sqlQuery += "AND CONTAINS([JsonData],@query) ";

        //    if (filter.OrderByValue != null && filter.OrderByValue.Any())
        //        sqlQuery += @"ORDER BY " + filter.OrderByValue.FirstOrDefault().ColId + " " + filter.OrderByValue.FirstOrDefault().Sort;
        //    else
        //        sqlQuery += @"ORDER BY [InsertedDate] DESC ";
        //    sqlQuery += @" OFFSET @page ROWS FETCH NEXT @limit ROWS ONLY 
        //                  SET TRANSACTION ISOLATION LEVEL READ COMMITTED;";

        //    return sqlQuery;
        //}
        private string GenerateSqlQuery(BaseParam<AuditFilter> filter)
        {
            var sqlBuilder = new StringBuilder();

            sqlBuilder.AppendLine("SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;");
            sqlBuilder.AppendLine($"SELECT [EventId], [InsertedDate], [LastUpdatedDate], [EventType], [ActionName], [ControllerName], [ResponseStatusCode], [Duration] FROM {filter.Filter.Service.ToString()}");
            sqlBuilder.AppendLine(" WHERE");
            sqlBuilder.AppendLine(" ((@idFrom IS NULL OR @idFrom = '') OR ([EventId] >= @idFrom))");
            sqlBuilder.AppendLine(" AND ((@idTo IS NULL OR @idTo = '') OR ([EventId] <= @idTo))");
            sqlBuilder.AppendLine(" AND ((@action IS NULL OR @action = '') OR [ActionName] = @action)");
            sqlBuilder.AppendLine(" AND ((@controll IS NULL OR @controll = '') OR [ControllerName] = @controll)");
            sqlBuilder.AppendLine(" AND ((@eventType IS NULL OR @eventType = '')OR [EventType] = @eventType)");
            sqlBuilder.AppendLine(" AND ((@responseStatusCode IS NULL OR @responseStatusCode = '') OR [ResponseStatusCode] = @responseStatusCode)");
            sqlBuilder.AppendLine(" AND ((@fromDate IS NULL OR @fromDate = '') OR ([InsertedDate] >= @fromDate))");
            sqlBuilder.AppendLine(" AND ((@toDate IS NULL OR @toDate = '') OR ([InsertedDate] <= @toDate))");
 
            if (!string.IsNullOrEmpty(filter.Filter.Query))
                sqlBuilder.AppendLine(" AND CONTAINS([JsonData], @query) ");

            if (filter.OrderByValue != null && filter.OrderByValue.Any())
                sqlBuilder.AppendLine($" ORDER BY {filter.OrderByValue.FirstOrDefault().ColId} {filter.OrderByValue.FirstOrDefault().Sort}");
            else
                sqlBuilder.AppendLine(" ORDER BY [InsertedDate] DESC");

            sqlBuilder.AppendLine($" OFFSET @page ROWS FETCH NEXT @limit ROWS ONLY;");
            sqlBuilder.AppendLine("SET TRANSACTION ISOLATION LEVEL READ COMMITTED;");

            return sqlBuilder.  ToString();
        }

        private string ExportSqlQuery(BaseParam<AuditFilter> filter)
        {
            var sqlBuilder = new StringBuilder();

            sqlBuilder.AppendLine("SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;");
            sqlBuilder.AppendLine($"SELECT * FROM {filter.Filter.Service.ToString()}");
            sqlBuilder.AppendLine(" WHERE");
            sqlBuilder.AppendLine(" ((@idFrom IS NULL OR @idFrom = '') OR ([EventId] >= @idFrom))");
            sqlBuilder.AppendLine(" AND ((@idTo IS NULL OR @idTo = '') OR ([EventId] <= @idTo))");
            sqlBuilder.AppendLine(" AND ((@action IS NULL OR @action = '') OR [ActionName] = @action)");
            sqlBuilder.AppendLine(" AND ((@controll IS NULL OR @controll = '') OR [ControllerName] = @controll)");
            sqlBuilder.AppendLine(" AND ((@eventType IS NULL OR @eventType = '')OR [EventType] = @eventType)");
            sqlBuilder.AppendLine(" AND ((@responseStatusCode IS NULL OR @responseStatusCode = '') OR [ResponseStatusCode] = @responseStatusCode)");
            sqlBuilder.AppendLine(" AND ((@fromDate IS NULL OR @fromDate = '') OR ([InsertedDate] >= @fromDate))");
            sqlBuilder.AppendLine(" AND ((@toDate IS NULL OR @toDate = '') OR ([InsertedDate] <= @toDate))");

            if (!string.IsNullOrEmpty(filter.Filter.Query))
                sqlBuilder.AppendLine(" AND CONTAINS([JsonData], @query)  ");

            if (filter.OrderByValue != null && filter.OrderByValue.Any())
                sqlBuilder.AppendLine($"ORDER BY {filter.OrderByValue.FirstOrDefault().ColId} {filter.OrderByValue.FirstOrDefault().Sort}");
            else
                sqlBuilder.AppendLine("ORDER BY [EventId] DESC");

            sqlBuilder.AppendLine($" OFFSET @page ROWS FETCH NEXT @limit ROWS ONLY; ");
            sqlBuilder.AppendLine(" SET TRANSACTION ISOLATION LEVEL READ COMMITTED;");

            return sqlBuilder.ToString();
        }

        //private string ExportSqlQuery(BaseParam<AuditFilter> filter)
        //{
        //    var sqlQuery = $@"
        //                SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
        //                SELECT * From "+filter.Filter.Service.ToString()+ @" 
        //                    WHERE   
        //                     ((@idFrom IS NULL OR @idFrom ='') OR ([EventId] >= @idFrom))
	       //                 AND ((@idTo IS NULL OR @idTo ='') OR ([EventId] <= @idTo))
        //                    AND ((@action IS NULL OR @action = '') OR [ActionName] = @action)
        //                    AND ((@controll IS NULL OR @controll = '' ) OR [ControllerName] = @controll)
        //                    AND ((@eventType IS NULL OR @eventType = '' ) OR [EventType] = @eventType)
        //                    AND ((@responseStatusCode IS NULL OR @responseStatusCode = '' ) OR [ResponseStatusCode] = @responseStatusCode) 
	       //                 AND ((@fromDate IS NULL OR @fromDate ='') OR ([InsertedDate] >= @fromDate))
	       //                 AND ((@toDate IS NULL OR @toDate ='') OR ([InsertedDate] <= @toDate))  ";

        //    if (!string.IsNullOrEmpty(filter.Filter.Query))
        //        sqlQuery += "AND CONTAINS([JsonData],@query) ";

        //    if (filter.OrderByValue != null && filter.OrderByValue.Any())
        //        sqlQuery += @"ORDER BY " + filter.OrderByValue.FirstOrDefault().ColId + " " + filter.OrderByValue.FirstOrDefault().Sort;
        //    else
        //        sqlQuery += @"ORDER BY [InsertedDate] DESC ";
        //    sqlQuery += @" SET TRANSACTION ISOLATION LEVEL READ COMMITTED;";

        //    return sqlQuery;
        //}


        public async Task<ServiceOutput> GetDashboardCountsAsync(AuditTable service)
        {
            var successQuery = @"
                    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                    SELECT COUNT([EventId]) FROM " + service.ToString() + @"
                        where InsertedDate >= DATEADD(HOUR, -24, GETDATE()) AND ResponseStatusCode=200 ;
                    SET TRANSACTION ISOLATION LEVEL READ COMMITTED;
                ";
            var failedQuery = @"
                    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                    SELECT COUNT([EventId]) FROM " + service.ToString() + @"
                        where InsertedDate >= DATEADD(HOUR, -24, GETDATE()) AND ResponseStatusCode<>200 ;
                    SET TRANSACTION ISOLATION LEVEL READ COMMITTED;
                ";
            var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            var successCount = await connection.QueryFirstOrDefaultAsync<int>(successQuery);
            var failedCount = await connection.QueryFirstOrDefaultAsync<int>(failedQuery);
            await connection.CloseAsync();

            var output = new DashboardCountDto()
            {
                SuccessQueries = successCount,
                FailedQueries = failedCount
            };
            return GetResponse(output);
        }

        public async Task<ServiceOutput> GetDashboardTopEventTypesAsync(AuditTable service)
        {
            var topEventsQuery = @"
                    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                    SELECT TOP 10  [EventType],COUNT([EventId]) as count  FROM " + service.ToString() + @"
                        where InsertedDate >= DATEADD(HOUR, -24, GETDATE())
                    GROUP BY [EventType]
                    ORDER BY count DESC;
                    SET TRANSACTION ISOLATION LEVEL READ COMMITTED;
                ";
            var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            var TopEvents = await connection.QueryAsync<TopEventDto>(topEventsQuery);
            await connection.CloseAsync();

            var output = new List<TopEventDto>();
            foreach (var item in TopEvents)
            {
                output.Add(item);
            }
            return GetResponse(output);
        }
        public async Task<ServiceOutput> ExportAsync(BaseParam<AuditFilter> filter)
        {
            if (filter == null || filter.Filter == null)
                return GetResponse(false, "filter can not be empty", false);
            var limit = filter.PageSize;
            var offset = --filter.PageNumber * filter.PageSize;
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {

                    var parameters = new DynamicParameters();
                    parameters.Add("@action", filter.Filter.ActionName);
                    parameters.Add("@controll", filter.Filter.ControllerName);
                    parameters.Add("@eventType", filter.Filter.EventType);
                    parameters.Add("@query", "%" + filter.Filter.Query + "%");
                    parameters.Add("@responseStatusCode", filter.Filter.ResponseStatusCode);
                    parameters.Add("@fromDate", filter.Filter.From);
                    parameters.Add("@toDate", filter.Filter.To);
                    parameters.Add("@idFrom", filter.Filter.IdFrom);
                    parameters.Add("@idTo", filter.Filter.IdTo);

                    await connection.OpenAsync();
                    var sqlQuery = ExportSqlQuery(filter);
                    var query = await connection.QueryAsync<AuditDto>(
                        sqlQuery, parameters,
                        commandType: CommandType.Text);
                    await connection.CloseAsync();
                    var resultExcelSheet = CreateExcelForAudit(query.ToList());
                    var base64 = Convert.ToBase64String(resultExcelSheet);

                    return GetResponse(new ExportAuditDto { Content = base64, FileName = "AuditReport.xlsx" });
                }
            }
            catch (Exception ex)
            {
                return GetResponse(false, ex.Message, false);

                // Handle the exception
                throw;
            }
        }

        private byte[] CreateExcelForAudit(List<AuditDto> result)
        {

            using (var workbook = new XLWorkbook())
            {

                var worksheet = workbook.Worksheets.Add("Search Logs Result");
                var currentRow = 1;

                worksheet.Cell(currentRow, 1).Value = "Id";
                worksheet.Cell(currentRow, 2).Value = "URL";
                worksheet.Cell(currentRow, 3).Value = "Controller";
                worksheet.Cell(currentRow, 4).Value = "Action";
                worksheet.Cell(currentRow, 5).Value = "Data";
                worksheet.Cell(currentRow, 6).Value = "Response Code";
                worksheet.Cell(currentRow, 7).Value = "Duration";
                worksheet.Cell(currentRow, 8).Value = "Date";
                foreach (var row in result)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = row.EventId;
                    worksheet.Cell(currentRow, 2).Value = row.EventType;
                    worksheet.Cell(currentRow, 3).Value = row.ControllerName;
                    worksheet.Cell(currentRow, 4).Value = row.ActionName;
                    worksheet.Cell(currentRow, 5).Value = row.JsonData;
                    worksheet.Cell(currentRow, 6).Value = row.ResponseStatusCode;
                    worksheet.Cell(currentRow, 7).Value = row.Duration;
                    worksheet.Cell(currentRow, 8).Value = row.InsertedDate;
                }


                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }

    }
}
