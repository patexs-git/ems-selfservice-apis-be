using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard
{
    public static class LiveDashboardCustomData
    {
        #region Handover
        public static Dictionary<int, CustomExportColumDBDictionary> GetHandoverCustomExportDBDictionary()
        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
    {
        {1,new CustomExportColumDBDictionary {ColumName="EmployeeCode",QueryName="EmployeeCode"}},
        {2,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},
        {3,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},
        {4,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobCode"}},
        {5,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobTitleEn"}},
        {6,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobTitleAr"}},
        {7,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="SectorEn"}},
        {8,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="SectorAr"}},
        {9,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentEn",QueryName="GeneralDepartmentEn"}},
        {10,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentAr",QueryName="GeneralDepartmentAr"}},
        {11,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="LocationEn"}},
        {12,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="LocationAr"}},
        {13,new CustomExportColumDBDictionary {ColumName="FutureJobTitleCode",QueryName="JobVacancy.Code as FutureJobTitleCode" }},
        {14,new CustomExportColumDBDictionary {ColumName="FutureJobTitleEN",QueryName="JobVacancy.JobTitleEN as FutureJobTitleEN"}},
        {15,new CustomExportColumDBDictionary {ColumName="FutureJobTitleAR",QueryName="JobVacancy.JobTitleAR as FutureJobTitleAR"}},
        {16,new CustomExportColumDBDictionary {ColumName="FutureSectorEN",QueryName="JobVacancy.SectorEN as FutureSectorEN" }},
        {17,new CustomExportColumDBDictionary {ColumName="FutureSectorAR",QueryName="JobVacancy.SectorAR as FutureSectorAR"}},
        {18,new CustomExportColumDBDictionary {ColumName="FutureGeneralDepartmentEN",QueryName="JobVacancy.GeneralDepartmentEN as FutureGeneralDepartmentEN"}},
        {19,new CustomExportColumDBDictionary {ColumName="FutureGeneralDepartmentAR",QueryName="JobVacancy.GeneralDepartmentAR as FutureGeneralDepartmentAR"}},
        {20,new CustomExportColumDBDictionary {ColumName="FutureLocationEN",QueryName="JobVacancy.LocationEN as FutureLocationEN"}},
        {21,new CustomExportColumDBDictionary {ColumName="FutureLocationAR",QueryName="JobVacancy.LocationAR as FutureLocationAR"}},
        {22,new CustomExportColumDBDictionary {ColumName="CurrentTaskAssigneeNameEn",QueryName="CurrentTaskAssigneeNameEn"}},
        {23,new CustomExportColumDBDictionary {ColumName="CurrentTaskAssigneeNameAr",QueryName="CurrentTaskAssigneeNameAr"}},
        {24,new CustomExportColumDBDictionary {ColumName="HandoverDate",QueryName="HandoverDate"}},
    };
            return CustomExportDBDictionary;
        }

        public static Dictionary<string, CustomExportColum> GetHandoverCustomExportHeadersDictionary()
        {
            return new Dictionary<string, CustomExportColum> {
             {"EmployeeCode",new CustomExportColum{NameAr="كود الوظيفة",NameEn="Job Cod"} },
             {"EmployeeNameEn",new CustomExportColum{NameAr=" الموظف",NameEn="Employee(En)"} },
             {"EmployeeNameAr",new CustomExportColum{NameAr="المنصب الحالي (عربى)",NameEn="Employee(Ar)"} },
             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },
             {"JobTitleEn",new CustomExportColum{NameAr="المنصب الحالي انجليزى",NameEn="Position Title(En)"} },
             {"JobTitleAr",new CustomExportColum{NameAr="المنصب الحالي عربي",NameEn="Position Title(Ar)"} },
             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة الحالية انجليزى",NameEn="Current Sector / Deputyship(En)"} },
             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },
             {"GeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة الحالية انجليزى",NameEn="Current General Department(En)"} },
             {"GeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة الحالية عربي",NameEn="Current General Department(Ar)"} },
             {"LocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },
             {"LocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },
             {"FutureJobTitleCode",new CustomExportColum{NameAr="كود المنصب المستقبلي",NameEn="Future Position Cod(en)"} },
             {"FutureJobTitleEN",new CustomExportColum{NameAr="المنصب المستقبلي انجليزي",NameEn="Future Position(en)"} },
             {"FutureJobTitleAR",new CustomExportColum{NameAr="المنصب المستقبلي عربي",NameEn="Future Position(Ar)"} },
             {"FutureSectorEN",new CustomExportColum{NameAr="القطاع / الوكالة المستقبلي انجليزي",NameEn="Future Sector / Deputyship(En)"} },
             {"FutureSectorAR",new CustomExportColum{NameAr="القطاع / الوكالة المستقبلي عربي",NameEn="Future Sector / Deputyship(Ar)"} },
             {"FutureGeneralDepartmentEN",new CustomExportColum{NameAr="الإدارة العامة المستقبلي انجليزي",NameEn="Future General Department(En)"} },
             {"FutureGeneralDepartmentAR",new CustomExportColum{NameAr="الإدارة العامة المستقبلي عربي",NameEn="Future General Department(Ar)"} },
             {"FutureLocationEN",new CustomExportColum{NameAr="الموقع المستقبلي انجليزي",NameEn="Future Location(En)"} },
             {"FutureLocationAR",new CustomExportColum{NameAr="الموقع المستقبلي عربي",NameEn="Future Locationt(Ar)"} },
             {"CurrentTaskAssigneeNameEn",new CustomExportColum{NameAr="حاليا مع عربي",NameEn="Currently With(En)"} },
             {"CurrentTaskAssigneeNameAr",new CustomExportColum{NameAr="حاليا مع انجليزى",NameEn="Currently With(AR)"} },
             {"HandoverDate",new CustomExportColum{NameAr="تاريخ الاستلام",NameEn="Recevie Date"} },
             };
        }
        #endregion

    }
}
