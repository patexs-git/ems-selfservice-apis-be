using System;
using System.Collections.Generic;
using System.Configuration.Internal;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using LinqKit;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using SelfService.Domain.Helpers;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EntrancePermissionRequestCheckTimesService.Dto;
using SelfService.Services.Services.EntrancePermissionService.Dto;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.EntrancePermissionRequestCheckTimesService
{
    public class EntrancePermissionRequestCheckTimesService :
        CrudService<EntrancePermissionRequestCheckTimes, AddRequestCheckTimesDto, RequestCheckTimesDto>,
        IEntrancePermissionRequestCheckTimesService
    {

        #region fields
        private readonly Language _language;
        private readonly IConfiguration _configuration;
        private readonly MicroServicesUrls _microServicesUrls;
        #endregion fields


        #region Constructors

        public EntrancePermissionRequestCheckTimesService(
            IServiceBaseParameter<EntrancePermissionRequestCheckTimes, Guid?> businessBaseParameter, MicroServicesUrls microServicesUrls, IConfiguration configuration) : base(
            businessBaseParameter)
        {
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
            _microServicesUrls = microServicesUrls;
            _configuration = configuration;
        }

        #endregion Constructors


        #region Public Methods
        public async Task<ServiceOutput> ExportToExcelCheckInTimesAsync(PermissionRequestFilter filter)
        {
            var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
            using (var connection = new SqlConnection(connectionString))
            {

                var lang = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName.ToLower();
                var parameters = new DynamicParameters();

                parameters.Add("@searchParameter", filter.SearchParameter);
                parameters.Add("@CheckInOutDate", filter.CheckInOutDate);

                await connection.OpenAsync();

                string sqlQuery = @"
                            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;                       
                            SELECT * 
                            FROM [dbo].[EntrancePermissionsRequestCheckingTimes] as e                            
						    WHERE
                            ((@CheckInOutDate IS NULL OR @CheckInOutDate ='') OR (CAST([e].[CheckInTime] AS DATE) = @CheckInOutDate OR CAST([e].[CheckOutTime] AS DATE) = @CheckInOutDate));
                            SET TRANSACTION ISOLATION LEVEL READ COMMITTED;";

                var results = await connection.QueryAsync<EntrancePermissionRequestCheckTimes>(
                         sqlQuery,
                         param: parameters,
                         commandType: CommandType.Text
                     );
                if (results.Any())
                {
                    string RequestsIdsCsv = string.Join(",", results.Select(a => a.RequestId.ToString()));
                    parameters.Add("@requestsIdsCsv", RequestsIdsCsv);

                    var requests = await connection.QueryAsync<EntrancePermissionRequests>(
                       @" 
                                SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; 
                                SELECT * FROM [EntrancePermissionsRequests] WHERE 
                                [Id] IN (SELECT value FROM STRING_SPLIT(@requestsIdsCsv, ',')) 
                                SET TRANSACTION ISOLATION LEVEL READ COMMITTED;
                   ",
                       param: parameters,
                       commandType: CommandType.Text
                    );
                    foreach (var requestCheckingTimes in results)
                    {
                        requestCheckingTimes.Request = requests.FirstOrDefault(r => r.Id == requestCheckingTimes.RequestId);

                    }
                }
                var requestPagedList = new List<List<RequestCheckTimesExportExcelDto>>();

                var data =
                    Mapper.Map<List<EntrancePermissionRequestCheckTimes>, List<RequestCheckTimesExportExcelDto>>(
                        results.ToList());
                //requestPagedList.Add(data.ToList());
                var requestsExcelSheet = CreateExcelForEntrancePermissionRequestCheckTimes(data, _language, filter.CheckInOutDate);
                var sheet = requestsExcelSheet.ToArray();
                var sheetBase64 = Convert.ToBase64String(sheet);
                return GetResponse(sheetBase64);
            }
        }

        #endregion Public Methods


        #region Private Methods
        private Expression<Func<EntrancePermissionRequestCheckTimes, bool>> PredicateBuilderFunction(
            PermissionRequestFilter filter, bool parent)
        {
            var predicate = PredicateBuilder.New<EntrancePermissionRequestCheckTimes>(true);
            if (filter == null) return predicate;

            if (filter.CheckInOutDate != null)
                predicate = predicate.And(e => e.CheckInTime.Value.Date == filter.CheckInOutDate.Value.Date || e.CheckOutTime.Value.Date == filter.CheckInOutDate.Value.Date);
            return predicate;
        }

        private List<byte> CreateExcelForEntrancePermissionRequestCheckTimes(List<RequestCheckTimesExportExcelDto> checkTimes, Language language, DateTime? checkInOutDate)
        {
            var arabicDay = checkInOutDate?.ToString("ddd",
                new CultureInfo("ar-AE"));
            var englishDay = checkInOutDate?.ToString("dddd");
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var excel = new ExcelPackage();
            var fileContent = new List<byte>();
            var workSheet = excel.Workbook.Worksheets.Add("Sheet1");
            workSheet.TabColor = Color.Black;
            workSheet.DefaultRowHeight = 12;
            workSheet.Cells.Style.Font.Size = 16;
            workSheet.Cells.AutoFitColumns();
            // set Image
            var rowIndex = 0;
            var colIndex = 5;
            var Height = 100;
            var Width = 400;
            using (var webClient = new WebClient())
            {
                var data = webClient.DownloadData(_microServicesUrls.DownloadFile + "/" + _configuration["NewGaztLogo"]);

                using (var mem = new MemoryStream(data))
                {
                    using (var image = Image.FromStream(mem))
                    {
                        // If you want it as Png
                        var excelImage = workSheet.Drawings.AddPicture("My Logo", image);
                        excelImage.SetPosition(rowIndex, 0, colIndex, 0);
                        excelImage.SetSize(Width, Height);
                    }
                }

            }


            //set sheet Borders 
            var modelRows = checkTimes.Count() + 1;
            var modelRange = "A2:N2" + modelRows;
            var modelTable = workSheet.Cells[modelRange];

            // Assign borders
            modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;


            // Sheet Main Header
            workSheet.Cells["A1:E1"].Merge = true;
            workSheet.Cells["H1:N1"].Merge = true;
            workSheet.Row(1).Height = 80;
            workSheet.Row(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            workSheet.Row(1).Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            workSheet.Row(1).Style.Font.Bold = true;
            workSheet.Cells["A1:N1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            var colFromHex = ColorTranslator.FromHtml("#0A3E1E");
            workSheet.Cells["A1:N1"].Style.Fill.BackgroundColor.SetColor(colFromHex);
            workSheet.Cells["A1:N1"].Style.Font.Color.SetColor(Color.Orange);
            workSheet.Cells["A1:N1"].Style.Font.Size = 22;
            workSheet.Cells["A1:N1"].AutoFitColumns();


            //Header of table
            //
            workSheet.Row(2).Height = 20;
            workSheet.Row(2).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            workSheet.Row(2).Style.Font.Bold = true;
            if (language == Language.Ar)
            {
                workSheet.Cells["A1:E1"].Value = "بيان زوار الهيئة ليوم" + " " + arabicDay;
                workSheet.Cells["H1:l1"].Value = checkInOutDate?.ToString("dd/MM/yyyy") + " " + "الموافق";
                workSheet.Cells[2, 1].Value = "رقم الطلب";
                workSheet.Cells[2, 2].Value = "رقم الهوية";
                workSheet.Cells[2, 3].Value = "اسم الزائر";
                workSheet.Cells[2, 3].Value = "اسم الزائر";
                workSheet.Cells[2, 4].Value = "رقم الجوال";
                workSheet.Cells[2, 5].Value = "المؤسسه";
                workSheet.Cells[2, 6].Value = "مقدم الطلب";
                workSheet.Cells[2, 7].Value = "الموقع";
                workSheet.Cells[2, 8].Value = "رقم المبنى";
                workSheet.Cells[2, 9].Value = "رقم الطابق";
                workSheet.Cells[2, 10].Value = "رقم البطاقة";
                workSheet.Cells[2, 11].Value = "وقت الدخول";
                workSheet.Cells[2, 12].Value = "اسم الموظف";
                workSheet.Cells[2, 13].Value = "وقت الخروج";
                workSheet.Cells[2, 14].Value = "اسم الموظف";
                foreach (var sheet in excel.Workbook.Worksheets) sheet.View.RightToLeft = true;
            }
            else
            {
                workSheet.Cells["A1:E1"].Value = "Statement of ZATCA Visitors" + " " + englishDay;
                workSheet.Cells["H1:l1"].Value = checkInOutDate?.ToString("dd/MM/yyyy");
                workSheet.Cells[2, 1].Value = "RequestId";
                workSheet.Cells[2, 2].Value = "NationalIdIqamaId";
                workSheet.Cells[2, 3].Value = "VisitorName";
                workSheet.Cells[2, 4].Value = "MobileNumber";
                workSheet.Cells[2, 5].Value = "CompanyName";
                workSheet.Cells[2, 6].Value = "RequesterName";
                workSheet.Cells[2, 7].Value = "Location";
                workSheet.Cells[2, 8].Value = "BuildingNumber";
                workSheet.Cells[2, 9].Value = "FloorNumber";
                workSheet.Cells[2, 10].Value = "CardNumber";
                workSheet.Cells[2, 11].Value = "CheckInTime";
                workSheet.Cells[2, 12].Value = "Employee Name";

                workSheet.Cells[2, 13].Value = "CheckOutTime";
                workSheet.Cells[2, 14].Value = "Employee Name ";
            }

            for (var i = 1; i < 15; i++)
            {
                workSheet.Cells[2, i].Style.Fill.PatternType = ExcelFillStyle.Solid;
                workSheet.Cells[2, i].Style.Fill.BackgroundColor.SetColor(Color.Orange);
                workSheet.Cells[2, i].AutoFitColumns();
                workSheet.Cells[2, i].Style.Font.Size = 16;
            }

            //Body of table
            //
            var recordIndex = 3;

            foreach (var visit in checkTimes)
            {
                workSheet.Cells[recordIndex, 1].Value = visit.RequestId;
                workSheet.Cells[recordIndex, 2].Value = visit.NationalIdIqamaId;
                workSheet.Cells[recordIndex, 3].Value = visit.VisitorName;
                workSheet.Cells[recordIndex, 4].Value = visit.MobileNumber;
                workSheet.Cells[recordIndex, 5].Value = visit.CompanyName;
                workSheet.Cells[recordIndex, 6].Value = visit.EmployeeName;
                workSheet.Cells[recordIndex, 7].Value = visit.Location;
                workSheet.Cells[recordIndex, 8].Value = visit.BuildingNumber;
                workSheet.Cells[recordIndex, 9].Value = visit.FloorNumber;
                workSheet.Cells[recordIndex, 10].Value = visit.CardNumber;
                if (visit.CheckInTime != null)
                    workSheet.Cells[recordIndex, 11].Value = visit.CheckInTime.Value.ToShortTimeString();
                workSheet.Cells[recordIndex, 12].Value = visit.CreatedByName;

                if (visit.CheckOutTime != null)
                    workSheet.Cells[recordIndex, 13].Value = visit.CheckOutTime.Value.ToShortTimeString();

                workSheet.Cells[recordIndex, 14].Value = visit.ModifiedByName;


                workSheet.Row(recordIndex).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                recordIndex++;
            }

            workSheet.Column(1).AutoFit();
            workSheet.Column(2).AutoFit();
            workSheet.Column(3).AutoFit();
            workSheet.Column(4).AutoFit();
            workSheet.Column(5).AutoFit();
            workSheet.Column(6).AutoFit();
            workSheet.Column(7).AutoFit();
            workSheet.Column(8).AutoFit();
            workSheet.Column(9).AutoFit();
            workSheet.Column(10).AutoFit();
            workSheet.Column(11).AutoFit();
            workSheet.Column(12).AutoFit();
            workSheet.Column(13).AutoFit();
            workSheet.Column(14).AutoFit();


            fileContent.AddRange(excel.GetAsByteArray());
            return fileContent.Count == 0 ? null : fileContent;
        }




        #endregion Private Methods
    }
}