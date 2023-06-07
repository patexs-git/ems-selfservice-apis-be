using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MoreLinq.Extensions;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using SelfService.Domain.Helpers;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EntrancePermissionService.Dto;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.EntrancePermissionService
{
    public class EntrancePermissionService :
        CrudService<EntrancePermissionRequests, AddPermissionRequestDto, PermissionRequestDto>,
        IEntrancePermissionService
    {
        #region Constructors

        public EntrancePermissionService(IServiceBaseParameter<EntrancePermissionRequests, Guid?> businessBaseParameter,
            MicroServicesUrls microServicesUrls , IConfiguration configuration)
            : base(businessBaseParameter)
        {
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
            _microServicesUrls = microServicesUrls;
            _configuration = configuration;
        }

        #endregion Constructors

        #region fields

        private readonly Language _language;
        private readonly MicroServicesUrls _microServicesUrls;
        private readonly IConfiguration _configuration;

        #endregion fields

        #region Public Methods

        public async Task<ServiceOutput> GetAllPagedAsync(BaseParam<PermissionRequestFilter> filter)
        {
            var limit = filter.PageSize;
            var offset = --filter.PageNumber * filter.PageSize;
            var query = await Repository.FindPagedAsync(PredicateBuilderFunction(filter.Filter, false), offset, limit,
                filter.OrderByValue, src => src.Include(r => r.RequestCheckingTimes));
            var statuses = await UnitOfWork.GetRepository<IRepository<EntrancePermissionRequestStatus>>().GetAllAsync();
            // used to update request status if it caused bad performance we will make aSQL job
            query.Item2.ForEach(async x => { await CheckRequestStatus(x); });
            Repository.UpdateRange(query.Item2);
            await UnitOfWork.CommitAsync();
            query.Item2.ForEach(x => { x.Status = statuses.FirstOrDefault(r => r.Id == x.StatusId); });
            var data =
                Mapper.Map<IEnumerable<EntrancePermissionRequests>, IEnumerable<PermissionRequestDto>>(query.Item2);
            data.ForEach(x =>
            {
                x.EmployeePhoto = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
                                  (x.EmployeeMail ?? x.EmployeeName);
            });
            return GetPaginatedResponse(data, query.Item1, Convert.ToInt32(Math.Ceiling((double)query.Item1 / limit)));
        }


        public async Task<ServiceOutput> ExportToExcelAsync(PermissionRequestFilter filter)
        {
            var requestPagedList = new List<List<PermissionRequestExportExcelDto>>();
            var query = await Repository.FindAllAsync(PredicateBuilderFunction(filter, false),
                include: src =>
                    src.Include(p => p.RequestCheckingTimes));
            var statuses = await UnitOfWork.GetRepository<IRepository<EntrancePermissionRequestStatus>>().GetAllAsync();
            var permissionRequestsEnumerable = query.ToList();
            permissionRequestsEnumerable.ForEach(async x => { await CheckRequestStatus(x); });
            Repository.UpdateRange(permissionRequestsEnumerable);
            await UnitOfWork.CommitAsync();
            permissionRequestsEnumerable.ForEach(x => { x.Status = statuses.FirstOrDefault(r => r.Id == x.StatusId); });
            var data =
                Mapper.Map<IEnumerable<EntrancePermissionRequests>, IEnumerable<PermissionRequestExportExcelDto>>(
                    permissionRequestsEnumerable);
            requestPagedList.Add(data.ToList());
          // var requestsExcelSheet = ExcelGeneratorEngine.CreateExcel(requestPagedList, _language);

          var requestsExcelSheet = CreateExcelForEntrancePermissionRequests(data.ToList(), _language,
              filter.VisitDateTimeFrom  , filter.VisitDateTimeTo);
            var sheet = requestsExcelSheet.ToArray();
            var sheetBase64 = Convert.ToBase64String(sheet);
            return GetResponse(sheetBase64);
        }

        private List<byte> CreateExcelForEntrancePermissionRequests(List<PermissionRequestExportExcelDto> checkTimes, Language language, DateTime? from, DateTime? to)
        {
            if (string.IsNullOrWhiteSpace(from.ToString()) || string.IsNullOrWhiteSpace(to.ToString()))
            {
                from = checkTimes.Select(a => a.From).OrderBy(a=>a.Date).FirstOrDefault();
                to = DateTime.UtcNow;
            }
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
            var modelRange = "A2:Q1" + modelRows;
            var modelTable = workSheet.Cells[modelRange];

            // Assign borders
            modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;


            // Sheet Main Header
            workSheet.Cells["A1:E1"].Merge = true;
            workSheet.Cells["H1:Q1"].Merge = true;

            workSheet.Row(1).Height = 80;
            workSheet.Row(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            workSheet.Row(1).Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            workSheet.Row(1).Style.Font.Bold = true;
            workSheet.Cells["A1:Q1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            var colFromHex = ColorTranslator.FromHtml("#0A3E1E");
            workSheet.Cells["A1:Q1"].Style.Fill.BackgroundColor.SetColor(colFromHex);
            workSheet.Cells["A1:Q1"].Style.Font.Color.SetColor(Color.Orange);
            workSheet.Cells["A1:Q1"].Style.Font.Size = 22;
            workSheet.Cells["A1:Q1"].AutoFitColumns();


            //Header of table
            //
            workSheet.Row(2).Height = 20;
            workSheet.Row(2).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            workSheet.Row(2).Style.Font.Bold = true;
            if (language == Language.Ar)
            {
                workSheet.Cells["A1:E1"].Value = "بيان زوار الهيئة";
                workSheet.Cells["H1:K1"].Value = "من" + "  " + from?.ToString("dd/MM/yyyy") + "  " + "‏إلى" + "  " + to?.ToString("dd/MM/yyyy");
                workSheet.Cells[2, 1].Value = "رقم الطلب";
                workSheet.Cells[2, 2].Value = "اسم الزائر";
                workSheet.Cells[2, 3].Value = "رقم الهوية";
                workSheet.Cells[2, 4].Value = "رقم الجوال";
                workSheet.Cells[2, 5].Value = "المؤسسه";
                workSheet.Cells[2, 6].Value = "سبب الزيارة";
                workSheet.Cells[2, 7].Value = "وقت الزيارة";
                workSheet.Cells[2, 8].Value = "القسم";
                workSheet.Cells[2, 9].Value = "اسم الموظف";
                workSheet.Cells[2, 10].Value = "البريد الالكترونى";
                workSheet.Cells[2, 11].Value = "الموقع";
                workSheet.Cells[2, 12].Value = "رقم المبنى";
                workSheet.Cells[2, 13].Value = "رقم الطابق";
                workSheet.Cells[2, 14].Value = "عدد الأيام";
                workSheet.Cells[2, 15].Value = "بداية وقت الزيارة";
                workSheet.Cells[2, 16].Value = "نهاية وقت الزيارة";
                workSheet.Cells[2, 17].Value = "حالة التصريح";
               
                foreach (var sheet in excel.Workbook.Worksheets) sheet.View.RightToLeft = true;
            }
            else
            {
                workSheet.Cells["A1:E1"].Value = "Statement of ZATCA Visitors";
                workSheet.Cells["H1:K1"].Value = "From" + "  " + from?.ToString("dd/MM/yyyy") + "  " + "To" +"  "+ to?.ToString("dd/MM/yyyy");
                workSheet.Cells[2, 1].Value = "RequestId";
                workSheet.Cells[2, 2].Value = "VisitorName";
                workSheet.Cells[2, 3].Value = "NationalIdIqamaId";
                workSheet.Cells[2, 4].Value = "MobileNumber";
                workSheet.Cells[2, 5].Value = "CompanyName";
                workSheet.Cells[2, 6].Value = "VisitReason";
                workSheet.Cells[2, 7].Value = "VisitTime";
                workSheet.Cells[2, 8].Value = "Department";
                workSheet.Cells[2, 9].Value = "EmployeeName";
                workSheet.Cells[2, 10].Value = "EmployeeMail";
                workSheet.Cells[2, 11].Value = "Location";
                workSheet.Cells[2, 12].Value = "BuildingNumber";
                workSheet.Cells[2, 13].Value = "FloorNumber";
                workSheet.Cells[2, 14].Value = "NumberOfDays";
                workSheet.Cells[2, 15].Value = "From";
                workSheet.Cells[2, 16].Value = "To";
                workSheet.Cells[2, 17].Value = "Status";
                
            }

            for (var i = 1; i < 18; i++)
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
                workSheet.Cells[recordIndex, 2].Value = visit.VisitorName;
                workSheet.Cells[recordIndex, 3].Value = visit.NationalIdIqamaId;
                workSheet.Cells[recordIndex, 4].Value = visit.MobileNumber;
                workSheet.Cells[recordIndex, 5].Value = visit.CompanyName;
                workSheet.Cells[recordIndex, 6].Value = visit.VisitReason;
                workSheet.Cells[recordIndex, 7].Value = visit.VisitTime;
                workSheet.Cells[recordIndex, 8].Value = visit.Department;
                workSheet.Cells[recordIndex, 9].Value = visit.EmployeeName;
                workSheet.Cells[recordIndex, 10].Value = visit.EmployeeMail;
                workSheet.Cells[recordIndex, 11].Value = visit.Location;
                workSheet.Cells[recordIndex, 12].Value = visit.BuildingNumber;
                workSheet.Cells[recordIndex, 13].Value = visit.FloorNumber;
                workSheet.Cells[recordIndex, 14].Value = visit.NumberOfDays;
                workSheet.Cells[recordIndex, 15].Value = visit.From.ToString("dd/MM/yyyy");
                workSheet.Cells[recordIndex, 16].Value = visit.To.ToString("dd/MM/yyyy");
                workSheet.Cells[recordIndex, 17].Value = visit.Status;
               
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
            workSheet.Column(15).AutoFit();
            workSheet.Column(16).AutoFit();
            workSheet.Column(17).AutoFit();


            fileContent.AddRange(excel.GetAsByteArray());
            return fileContent.Count == 0 ? null : fileContent;
        }



        #endregion Public Methods


        #region Private Methods

        private Expression<Func<EntrancePermissionRequests, bool>> PredicateBuilderFunction(
            PermissionRequestFilter filter, bool parent)
        {
            var predicate = PredicateBuilder.New<EntrancePermissionRequests>(true);
            if (filter == null) return predicate;
            if (!string.IsNullOrEmpty(filter.SearchParameter))
            {
                predicate = predicate.Or(b => b.VisitorName.ToLower().Contains(filter.SearchParameter.ToLower()));
                predicate = predicate.Or(b => b.RequestOrder.ToLower().Contains(filter.SearchParameter.ToLower()));
                predicate = predicate.Or(b => b.NationalIdIqamaId.ToLower().Contains(filter.SearchParameter.ToLower()));
                predicate = predicate.Or(b => b.MobileNumber.ToLower().Contains(filter.SearchParameter.ToLower()));
                predicate = predicate.Or(b => b.RequestCheckingTimes.Select(c=>c.CardNumber.ToLower()).Contains(filter.SearchParameter.ToLower()));
                predicate = predicate.Or(b => b.Id.ToString().ToLower() == filter.SearchParameter.ToLower());
            }
            else
            {
                if (filter.VisitDateTimeFrom != null && filter.VisitDateTimeTo != null)
                    predicate = predicate.And(e => e.VisitDateTimeTo >= filter.VisitDateTimeFrom && e.VisitDateTimeFrom <= filter.VisitDateTimeTo);

                //if (filter.VisitDateTimeFrom != null)
                //    predicate = predicate.Or(e => e.VisitDateTimeTo >= filter.VisitDateTimeFrom && e.VisitDateTimeTo <= filter.VisitDateTimeTo);
            }

            return predicate;
        }

        private async Task<int> CheckRequestStatus(EntrancePermissionRequests requests)
        {
            var statusId = 2;
            if (DateTime.Now >= requests.VisitDateTimeFrom && DateTime.Now <= requests.VisitDateTimeTo)
                requests.StatusId = 1;
            else if (DateTime.Now > requests.VisitDateTimeTo) requests.StatusId = 3;

            return statusId;
        }

        #endregion Private Methods
    }
}