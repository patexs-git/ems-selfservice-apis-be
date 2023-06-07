using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using OfficeOpenXml;
using ServiceStack;
using Youxel.Dtos;

namespace SelfService.Domain.Helpers
{
    public class ExcelGeneratorEngine
    {
        /// <summary>
        /// Create Execl Sheet 
        /// this funcation take List<List<T>> of generic class or dto and convert parent list to data set and inner list to data table
        /// using ToDataTable() and  add data tables in data set and send data set to WriteDataTableToExcel()
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static List<byte> CreateExcel<T>(List<List<T>> list, Language language)
        {
            DataSet ds = new DataSet();
            foreach (var item in list)
            {
                DataTable dt = new DataTable();
                dt = ToDataTable<T>(item);
                dt.TableName = $"{dt.TableName}_{list.IndexOf(item)}_{Guid.NewGuid()}";
                ds.Tables.Add(dt);
            }
            return WriteDataTableToExcel(ds, language);
        }

        public static List<byte> CreateExcel<T1, T2>(List<T1> requests, List<T2> activities, Language language)
        {
            DataSet ds = new DataSet();

            DataTable dt = new DataTable();
            dt = ToDataTable<T1>(requests);
            dt.TableName = $"Requests";
            ds.Tables.Add(dt);

            dt = new DataTable();
            dt = ToDataTable<T2>(activities);
            dt.TableName = $"Activities";
            ds.Tables.Add(dt);

            return WriteDataTableToExcel(ds, language, new List<string> { "Requests", "Activities" });
        }

        /// <summary>
        /// write data set in excel sheet
        /// this funcation take data set as parameter to loop in data tables in dataset to create sheet in excel file with data table 
        /// and convert excel file to list<byte> 
        /// </summary>
        /// <param name="ds"></param>
        /// <returns></returns>
        private static List<byte> WriteDataTableToExcel(DataSet ds, Language language, List<string> customSheetNames = null)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var packge = new ExcelPackage())
            {
                List<byte> fileContent = new List<byte>();
                foreach (DataTable item in ds.Tables)
                {
                    var workSheet = customSheetNames == null
                        ? packge.Workbook.Worksheets.Add($"Sheet{ds.Tables.IndexOf(item) + 1}")
                        : packge.Workbook.Worksheets.Add(customSheetNames[ds.Tables.IndexOf(item)]);

                    workSheet.Cells["A1"].LoadFromDataTable(item, true);
                }

                if (language == Language.Ar)
                {
                    foreach (var sheet in packge.Workbook.Worksheets)
                    {
                        sheet.View.RightToLeft = true;
                    }
                }

                fileContent.AddRange(packge.GetAsByteArray());
                if (fileContent == null || fileContent.Count == 0)
                {
                    return null;
                }
                return fileContent;
            }
        }
        /// <summary>
        /// convert List of T class or Dto to data table
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items"></param>
        /// <returns></returns>
        private static DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties by using reflection   
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names  
                dataTable.Columns.Add(prop.Name);
            }
           // dataTable.Columns.Add("JobCode");
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            return dataTable;
        }

        public static byte[] WriteToExcel<T>(List<T> rows, string sheetName, string[] headers = null, string[] colNames=null, Func<T, object[]> formatterFunc = null)
        {
            using (var ms = new MemoryStream())
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var p = new ExcelPackage(ms))
                {
                    var row = 1;
                    var col = 1;
                    var ws = p.Workbook.Worksheets.Add(sheetName);
                    string localHeader = string.Empty;

                    var pis = typeof(T).GetProperties();

                    foreach (var head in headers ?? pis.Where(pi => !Attribute.IsDefined(pi, typeof(System.ComponentModel.BrowsableAttribute))).Select(pi => pi.Name).ToArray())
                    {

                        ws.Cells[row, col++].Value = head;
                    }

                    System.Drawing.Image img = null;
                    foreach (var o in rows)
                    {
                        row++;
                        col = 1;
                        foreach(var colName in colNames)
                        {
                            var val = o.GetType().GetProperty(colName).GetValue(o, null);
                            if (val is DateTime)
                            {
                                DateTime dd = (DateTime)val;
                                ws.Cells[row, col++].Value = dd.Day + "/" + dd.Month + "/" + dd.Year;
                            }
                            else
                            {
                                ws.Cells[row, col++].Value = val;
                            }
                        }
                    }
                    ws.Cells.AutoFitColumns();
                    return p.GetAsByteArray();
                }
            }
        }
    }
}
