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


        #region OpenVacancyCard
        public static Dictionary<int, CustomExportColumDBDictionary> GetOpenedVacanciesCustomExportDBDictionary()
        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
            {
                {1,new CustomExportColumDBDictionary {ColumName="Code",QueryName="Code"}},
                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEN",QueryName="JobTitleEn"}},
                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAR",QueryName="JobTitleAr"}},
                {4,new CustomExportColumDBDictionary {ColumName="SectorEN",QueryName="SectorEn"}},
                {5,new CustomExportColumDBDictionary {ColumName="SectorAR",QueryName="SectorAr"}},
                {6,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentEN",QueryName="GeneralDepartmentEn"}},
                {7,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentAR",QueryName="GeneralDepartmentAr"}},
                {8,new CustomExportColumDBDictionary {ColumName="LocationEN",QueryName="LocationEn"}},
                {9,new CustomExportColumDBDictionary {ColumName="LocationAR",QueryName="LocationAr"}},
                {10,new CustomExportColumDBDictionary {ColumName="DepartmentEN",QueryName="DepartmentEn"}},
                {11,new CustomExportColumDBDictionary {ColumName="DepartmentAR",QueryName="DepartmentAr"}},
                {12,new CustomExportColumDBDictionary {ColumName="StartDate",QueryName="StartDate"}},
            };

            return CustomExportDBDictionary;
        }

        public static Dictionary<string, CustomExportColum> GetOpenedVacanciesCustomExportHeadersDictionary()
        {
            return new Dictionary<string, CustomExportColum> {
             {"Code",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },
             {"JobTitleEN",new CustomExportColum{NameAr="المنصب الحالي انجليزى",NameEn="Position Title(En)"} },
             {"JobTitleAR",new CustomExportColum{NameAr="المنصب الحالي عربي",NameEn="Position Title(Ar)"} },
             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة الحالية انجليزى",NameEn="Current Sector / Deputyship(En)"} },
             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },
             {"GeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة الحالية انجليزى",NameEn="Current General Department(En)"} },
             {"GeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة الحالية عربي",NameEn="Current General Department(Ar)"} },
             {"LocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn=" Location(En)"} },
             {"LocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn=" Location(Ar)"} },
             {"DepartmentAr",new CustomExportColum{NameAr="الإدارة الحالية انجليزى",NameEn="Department(En)"} },
             {"DepartmentEn",new CustomExportColum{NameAr="الإدارة الحالية عربي",NameEn="Department(Ar)"} },
             {"StartDate",new CustomExportColum{NameAr="تاريخ البدء",NameEn="Start Date"} },
             };
        }
        #endregion

        #region VacanciesRequestedForHiring
        public static Dictionary<int, CustomExportColumDBDictionary> GetVacanciesRequestedForHiringExportDBDictionary()
        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
            {
                {1,new CustomExportColumDBDictionary {ColumName="Code",QueryName="Code"}},
                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEN",QueryName="JobTitleEn"}},
                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAR",QueryName="JobTitleAr"}},
                {4,new CustomExportColumDBDictionary {ColumName="SectorEN",QueryName="SectorEn"}},
                {5,new CustomExportColumDBDictionary {ColumName="SectorAR",QueryName="SectorAr"}},
                {6,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentEN",QueryName="GeneralDepartmentEn"}},
                {7,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentAR",QueryName="GeneralDepartmentAr"}},
                {8,new CustomExportColumDBDictionary {ColumName="LocationEN",QueryName="LocationEn"}},
                {9,new CustomExportColumDBDictionary {ColumName="LocationAR",QueryName="LocationAr"}},
                {10,new CustomExportColumDBDictionary {ColumName="HiringMangerEmail",QueryName="HiringMangerEmail"}},
                {11,new CustomExportColumDBDictionary {ColumName="HRBPEmail",QueryName="HRBPEmail"}},
            };
            return CustomExportDBDictionary;
        }

        public static Dictionary<string, CustomExportColum> GetVacanciesRequestedForHiringCustomExportHeadersDictionary()
        {
            return new Dictionary<string, CustomExportColum> 
            {
                 {"Code",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },
                 {"JobTitleEn",new CustomExportColum{NameAr="المنصب الحالي انجليزى",NameEn="Position Title(En)"} },
                 {"JobTitleAr",new CustomExportColum{NameAr="المنصب الحالي عربي",NameEn="Position Title(Ar)"} },
                 {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة الحالية انجليزى",NameEn="Current Sector / Deputyship(En)"} },
                 {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },
                 {"GeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة الحالية انجليزى",NameEn="Current General Department(En)"} },
                 {"GeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة الحالية عربي",NameEn="Current General Department(Ar)"} },
                 {"LocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },
                 {"LocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },


                 {"HiringMangerEmail",new CustomExportColum{NameAr="إسم مدير التوظيف",NameEn="Hiring Manager Name (En)"} },
                 {"HRBPEmail",new CustomExportColum{NameAr=" اسم شريك أعمال الموارد البشرية",NameEn="HRBP Name(Ar)"} },

            };
        }
        #endregion

        #region VacanciesPosted
        public static Dictionary<int, CustomExportColumDBDictionary> GetVacanciesPostedExportDBDictionary()
        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
            {
                {1,new CustomExportColumDBDictionary {ColumName="Code",QueryName="Code"}},
                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEN",QueryName="JobTitleEn"}},
                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAR",QueryName="JobTitleAr"}},
                {4,new CustomExportColumDBDictionary {ColumName="SectorEN",QueryName="SectorEn"}},
                {5,new CustomExportColumDBDictionary {ColumName="SectorAR",QueryName="SectorAr"}},
                {6,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentEN",QueryName="GeneralDepartmentEn"}},
                {7,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentAR",QueryName="GeneralDepartmentAr"}},
                {8,new CustomExportColumDBDictionary {ColumName="LocationEN",QueryName="LocationEn"}},
                {9,new CustomExportColumDBDictionary {ColumName="LocationAR",QueryName="LocationAr"}},
                {10,new CustomExportColumDBDictionary {ColumName="HRBPEmail",QueryName="HRBPEmail"}},

                {11,new CustomExportColumDBDictionary {ColumName="PostingStatusEN",QueryName="PostingStatusEN"}},
                {12,new CustomExportColumDBDictionary {ColumName="PostingStatusAR",QueryName="PostingStatusAR"}},


                {13,new CustomExportColumDBDictionary {ColumName="SlaStatusEN",QueryName="SlaStatusEN"}},
                {14,new CustomExportColumDBDictionary {ColumName="SlaStatusAR",QueryName="SlaStatusAR"}},

                {15,new CustomExportColumDBDictionary {ColumName="StartDatePosting",QueryName="StartDatePosting"}},
                {16,new CustomExportColumDBDictionary {ColumName="EndDatePosting",QueryName="EndDatePosting"}},

            };
            return CustomExportDBDictionary;
        }

        public static Dictionary<string, CustomExportColum> GetVacanciesPostedCustomExportHeadersDictionary()
        {
            return new Dictionary<string, CustomExportColum>
            {
                 {"Code",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },
                 {"JobTitleEn",new CustomExportColum{NameAr="المنصب الحالي انجليزى",NameEn="Position Title(En)"} },
                 {"JobTitleAr",new CustomExportColum{NameAr="المنصب الحالي عربي",NameEn="Position Title(Ar)"} },
                 {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة الحالية انجليزى",NameEn="Current Sector / Deputyship(En)"} },
                 {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },
                 {"GeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة الحالية انجليزى",NameEn="Current General Department(En)"} },
                 {"GeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة الحالية عربي",NameEn="Current General Department(Ar)"} },
                 {"LocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },
                 {"LocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },

                 {"HRBPEmail",new CustomExportColum{NameAr=" اسم شريك أعمال الموارد البشرية",NameEn="HRBP Name(Ar)"} },

                 {"PostingStatusEN",new CustomExportColum{NameAr="حالة النشر ",NameEn="Posting status(En)"} },
                 {"PostingStatusAR",new CustomExportColum{NameAr="حالة النشر ",NameEn="Posting status(Ar)"} },

                 {"SlaStatusEN",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(En)"} },
                 {"SlaStatusAR",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(Ar)"} },

                 {"StartDatePosting",new CustomExportColum{NameAr="تاريخ بداية النشر",NameEn="Start Posting Date (En)"} },
                 {"EndDatePosting",new CustomExportColum{NameAr="تاريخ نهاية النشر",NameEn="End Posting Date (Ar)"} },

            };
        }
        #endregion

        #region JobApplications
        public static Dictionary<int, CustomExportColumDBDictionary> GetJobApplicationsExportDBDictionary()
        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
            {
                {1,new CustomExportColumDBDictionary {ColumName="EmployeeCode",QueryName="EmployeeCode"}},
                {2,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},
                {3,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},
                {4,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.Code as JobCode"}},
                {5,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEn as JobTitleEn"}},
                {6,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAr as JobTitleAr"}},
                {7,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy.SectorEn as SectorEn"}},
                {8,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAr as SectorAr"}},
                {9,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEn as LocationEn"}},
                {10,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAr as LocationAr"}},

                {11,new CustomExportColumDBDictionary {ColumName="CurrentSectorEn",QueryName="SectorEn as CurrentSectorEn"}},
                {12,new CustomExportColumDBDictionary  {ColumName="CurrentSectorAr",QueryName="SectorAr as CurrentSectorAr"}},
                {13,new CustomExportColumDBDictionary {ColumName="CurrentLocationEn",QueryName="LocationEn as CurrentLocationEn"}},
                {14,new CustomExportColumDBDictionary {ColumName="CurrentLocationAr",QueryName="LocationAr as CurrentLocationAr"}},
                {15,new CustomExportColumDBDictionary {ColumName="SlaStatusEN",QueryName="JobVacancy.SlaStatusEN as SlaStatusEN"}},
                {16,new CustomExportColumDBDictionary {ColumName="SlaStatusAR",QueryName="JobVacancy.SlaStatusAR as SlaStatusAR"}},

                {17,new CustomExportColumDBDictionary {ColumName="EndDatePosting",QueryName="JobVacancy.EndDatePosting as EndDatePosting"}},
                {18,new CustomExportColumDBDictionary  {ColumName="CreatedDate",QueryName="CreatedDate"}},


            };

            return CustomExportDBDictionary;
        }

        public static Dictionary<string, CustomExportColum> GetJobApplicationsCustomExportHeadersDictionary()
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
             {"LocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn=" Location(En)"} },
             {"LocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn=" Location(Ar)"} },

             {"CurrentSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },
             {"CurrentSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },
             {"CurrentLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },
             {"EndDatePosting",new CustomExportColum{NameAr="تاريخ نهاية النشر",NameEn="End Posting Date"} },
             {"CreatedDate",new CustomExportColum{NameAr="تاريخ بداية النشر",NameEn="Start Posting Date"} },

             {"SlaStatusEN",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(En)"} },
             {"SlaStatusAR",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(Ar)"} },
             };
        }
        #endregion

        #region AppsInCurrentManagerApprovalStage
        public static Dictionary<int, CustomExportColumDBDictionary> GetAppsInCurrentManagerApprovalStageExportDBDictionary()
        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
            {
                {1,new CustomExportColumDBDictionary {ColumName="EmployeeCode",QueryName="EmployeeCode"}},
                {2,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},
                {3,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},
                {4,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.Code as JobCode"}},
                {5,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEn as JobTitleEn"}},
                {6,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAr as JobTitleAr"}},
                {7,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy.SectorEn as SectorEn"}},
                {8,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAr as SectorAr"}},
                {9,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEn as LocationEn"}},
                {10,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAr as LocationAr"}},

                {11,new CustomExportColumDBDictionary {ColumName="CurrentSectorEn",QueryName="SectorEn as CurrentSectorEn"}},
                {12,new CustomExportColumDBDictionary  {ColumName="CurrentSectorAr",QueryName="SectorAr as CurrentSectorAr"}},
                {13,new CustomExportColumDBDictionary {ColumName="CurrentLocationEn",QueryName="LocationEn as CurrentLocationEn"}},
                {14,new CustomExportColumDBDictionary {ColumName="CurrentLocationAr",QueryName="LocationAr as CurrentLocationAr"}},
                {15,new CustomExportColumDBDictionary {ColumName="SlaStatusEN",QueryName="SlaStatusEN"}},
                {16,new CustomExportColumDBDictionary {ColumName="SlaStatusAR",QueryName="SlaStatusAR"}},

                {17,new CustomExportColumDBDictionary  {ColumName="CreatedDate",QueryName="CreatedDate"}},

            };

            return CustomExportDBDictionary;
        }

        public static Dictionary<string, CustomExportColum> GetAppsInCurrentManagerApprovalStageCustomExportHeadersDictionary()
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
             {"LocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn=" Location(En)"} },
             {"LocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn=" Location(Ar)"} },
 
             {"CurrentSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },
             {"CurrentSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },
             {"CurrentLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },
             {"CreatedDate",new CustomExportColum{NameAr="تاريخ بداية النشر",NameEn="Start Posting Date"} },

             {"SlaStatusEN",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(En)"} },
             {"SlaStatusAR",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(Ar)"} },
             };
        }
        #endregion

        #region appsInRecruiterScreeningStage
        public static Dictionary<int, CustomExportColumDBDictionary> GetAppsInRecruiterScreeningStageExportDBDictionary()
        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
            {
                
                {1,new CustomExportColumDBDictionary {ColumName="Code",QueryName="Code"}},
                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobTitleEn"}},
                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobTitleAr"}},
                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="SectorEn"}},
                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="SectorAr"}},

                {6,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentEn",QueryName="GeneralDepartmentEn"}},
                {7,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentAr",QueryName="GeneralDepartmentAr"}},
               
                {8,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="LocationEn"}},
                {9,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="LocationAr"}},

                {10,new CustomExportColumDBDictionary {ColumName="DepartmentEn",QueryName="DepartmentEn"}},
                {11,new CustomExportColumDBDictionary {ColumName="DepartmentAr",QueryName="DepartmentAr"}},
                

                {12,new CustomExportColumDBDictionary {ColumName="SlaStatusEN",QueryName="SlaStatusEN"}},
                {13,new CustomExportColumDBDictionary {ColumName="SlaStatusAR",QueryName="SlaStatusAR"}},

                {14,new CustomExportColumDBDictionary {ColumName="RecruiterNameEn",QueryName="RecruiterNameEn"}},
                {15,new CustomExportColumDBDictionary {ColumName="RecruiterNameAr",QueryName="RecruiterNameAr"}},
                

                {16,new CustomExportColumDBDictionary {ColumName="EndDatePosting",QueryName="EndDatePosting"}},
                {17,new CustomExportColumDBDictionary  {ColumName="CreatedDate",QueryName="CreatedDate"}},



            };

            return CustomExportDBDictionary;
        }

        public static Dictionary<string, CustomExportColum> GetAppsInRecruiterScreeningStageCustomExportHeadersDictionary()
        {
            return new Dictionary<string, CustomExportColum> {
            

                 {"Code",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },
                 {"JobTitleEn",new CustomExportColum{NameAr="المنصب الحالي انجليزى",NameEn="Position Title(En)"} },
                 {"JobTitleAr",new CustomExportColum{NameAr="المنصب الحالي عربي",NameEn="Position Title(Ar)"} },
                 {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة الحالية انجليزى",NameEn="Current Sector / Deputyship(En)"} },
                 {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },
                 {"GeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة الحالية انجليزى",NameEn="Current General Department(En)"} },
                 {"GeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة الحالية عربي",NameEn="Current General Department(Ar)"} },
                 {"DepartmentAr",new CustomExportColum{NameAr="الإدارة الحالية انجليزى",NameEn="Department(En)"} },
                 {"DepartmentEn",new CustomExportColum{NameAr="الإدارة الحالية عربي",NameEn="Department(Ar)"} },
                 {"LocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },
                 {"LocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },

                 {"SlaStatusEN",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(En)"} },
                 {"SlaStatusAR",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(Ar)"} },

                 {"RecruiterNameAr",new CustomExportColum{NameAr="اسم أخصائي التوظيف",NameEn="Recruiter Name (En)"} },
                 {"RecruiterNameEn",new CustomExportColum{NameAr="اسم أخصائي التوظيف",NameEn="Recruiter Name(Ar)"} },

                 {"EndDatePosting",new CustomExportColum{NameAr="تاريخ نهاية النشر",NameEn="End Posting Date (Ar)"} },
                 {"CreatedDate",new CustomExportColum{NameAr="تاريخ بداية النشر",NameEn="Start Posting Date"} },


             };
        }
        #endregion

        #region AppsInInterviewStage
        public static Dictionary<int, CustomExportColumDBDictionary> GetAppsInInterviewStageExportDBDictionary()
        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
            {

                {1,new CustomExportColumDBDictionary {ColumName="EmployeeCode",QueryName="EmployeeCode"}},
                {2,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},
                {3,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},

                {4,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.Code as JobCode"}},
                {5,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEn as JobTitleEn"}},
                {6,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAr as JobTitleAr"}},
                {7,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy.SectorEn as SectorEn"}},
                {8,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAr as SectorAr"}},
                {9,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEn as LocationEn"}},
                {10,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAr as LocationAr"}},

                {11,new CustomExportColumDBDictionary {ColumName="StartDate",QueryName="JobVacancy.StartDate as StartDate"}},

                {12,new CustomExportColumDBDictionary {ColumName="SlaStatusEN",QueryName="JobVacancy.SlaStatusEN as SlaStatusEN"}},
                {13,new CustomExportColumDBDictionary {ColumName="SlaStatusAR",QueryName="JobVacancy.SlaStatusAR as SlaStatusAR"}},

                {14,new CustomExportColumDBDictionary {ColumName="RecruiterNameEn",QueryName="JobVacancy.RecruiterNameEn as RecruiterNameEn"}},
                {15,new CustomExportColumDBDictionary {ColumName="RecruiterNameAr",QueryName="JobVacancy.RecruiterNameAr as RecruiterNameAr"}},
                
                {16,new CustomExportColumDBDictionary  {ColumName="CreatedDate",QueryName="CreatedDate"}},

                {17,new CustomExportColumDBDictionary {ColumName="CurrentSectorEn",QueryName="SectorEn as CurrentSectorEn"}},
                {18,new CustomExportColumDBDictionary {ColumName="CurrentSectorAr",QueryName="SectorAr as CurrentSectorAr"}},
                {19,new CustomExportColumDBDictionary {ColumName="CurrentLocationEn",QueryName="LocationEn as CurrentLocationEn"}},
                {20,new CustomExportColumDBDictionary {ColumName="CurrentLocationAr",QueryName="LocationAr as CurrentLocationAr"}},

            };

            return CustomExportDBDictionary;
        }

        public static Dictionary<string, CustomExportColum> GetAppsInInterviewStageCustomExportHeadersDictionary()
        {
            return new Dictionary<string, CustomExportColum> {

             {"EmployeeCode",new CustomExportColum{NameAr="كود الوظيفة",NameEn="Job Cod"} },
             {"EmployeeNameEn",new CustomExportColum{NameAr=" الموظف",NameEn="Employee(En)"} },
             {"EmployeeNameAr",new CustomExportColum{NameAr="المنصب الحالي (عربى)",NameEn="Employee(Ar)"} },

             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },
             {"JobTitleEn",new CustomExportColum{NameAr="المنصب انجليزى",NameEn="Position Title(En)"} },
             {"JobTitleAr",new CustomExportColum{NameAr="المنصب عربي",NameEn="Position Title(Ar)"} },
             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn=" Sector / Deputyship(En)"} },
             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة عربي",NameEn=" Sector / Deputyship(Ar)"} },
             {"LocationEn",new CustomExportColum{NameAr="الموقع انجليزي",NameEn=" Location(En)"} },
             {"LocationAr",new CustomExportColum{NameAr="الموقع عربي",NameEn=" Location(Ar)"} },
             {"StartDate",new CustomExportColum{NameAr="تاريخ البدء",NameEn="Start Date"} },

             {"CurrentSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },
             {"CurrentSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },
             {"CurrentLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },

             {"CreatedDate",new CustomExportColum{NameAr="تاريخ بداية النشر",NameEn="Start Posting Date"} },

             {"SlaStatusEN",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(En)"} },
             {"SlaStatusAR",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(Ar)"} },

             {"RecruiterNameAr",new CustomExportColum{NameAr="اسم أخصائي التوظيف",NameEn="Recruiter Name (En)"} },
             {"RecruiterNameEn",new CustomExportColum{NameAr="اسم أخصائي التوظيف",NameEn="Recruiter Name(Ar)"} },

             };
        }
        #endregion

        #region AppsInAssessmentStage
        public static Dictionary<int, CustomExportColumDBDictionary> GetAppsInAssessmentStageExportDBDictionary()
        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
            {
                {1,new CustomExportColumDBDictionary {ColumName="EmployeeCode",QueryName="EmployeeCode"}},
                {2,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},
                {3,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},

                {4,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.Code as JobCode"}},
                {5,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEn as JobTitleEn"}},
                {6,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAr as JobTitleAr"}},
                {7,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy.SectorEn as SectorEn"}},
                {8,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAr as SectorAr"}},
                {9,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEn as LocationEn"}},
                {10,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAr as LocationAr"}},



                {11,new CustomExportColumDBDictionary {ColumName="CurrentSectorEn",QueryName="SectorEn as CurrentSectorEn"}},
                {12,new CustomExportColumDBDictionary  {ColumName="CurrentSectorAr",QueryName="SectorAr as CurrentSectorAr"}},
                {13,new CustomExportColumDBDictionary {ColumName="CurrentLocationEn",QueryName="LocationEn as CurrentLocationEn"}},
                {14,new CustomExportColumDBDictionary {ColumName="CurrentLocationAr",QueryName="LocationAr as CurrentLocationAr"}},
                {15,new CustomExportColumDBDictionary {ColumName="SlaStatusEN",QueryName="JobVacancy.SlaStatusEN as SlaStatusEN"}},
                {16,new CustomExportColumDBDictionary {ColumName="SlaStatusAR",QueryName="JobVacancy.SlaStatusAR as SlaStatusAR"}},

                {17,new CustomExportColumDBDictionary {ColumName="RecruiterNameEn",QueryName="JobVacancy.RecruiterNameEn as RecruiterNameEn"}},
                {18,new CustomExportColumDBDictionary {ColumName="RecruiterNameAr",QueryName="JobVacancy.RecruiterNameAr as RecruiterNameAr"}},
                
                {19,new CustomExportColumDBDictionary {ColumName="EndDatePosting",QueryName="JobVacancy.EndDatePosting as EndDatePosting"}},

                {20,new CustomExportColumDBDictionary  {ColumName="CreatedDate",QueryName="CreatedDate"}},

                {21,new CustomExportColumDBDictionary  {ColumName="IsAssessmentDone",QueryName="JobVacancy.IsAssessmentDone as IsAssessmentDone"}},


            };

            return CustomExportDBDictionary;
        }

        public static Dictionary<string, CustomExportColum> GetAppsInAssessmentStageExportHeadersDictionary()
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
             {"LocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn=" Location(En)"} },
             {"LocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn=" Location(Ar)"} },

             {"CurrentSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },
             {"CurrentSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },
             {"CurrentLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },
             {"CreatedDate",new CustomExportColum{NameAr="تاريخ بداية النشر",NameEn="Start Posting Date"} },

             {"SlaStatusEN",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(En)"} },
             {"SlaStatusAR",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(Ar)"} },

             {"IsAssessmentDone",new CustomExportColum{NameAr="حالة التقييم",NameEn="Assessment status "} },
             {"RecruiterNameAr",new CustomExportColum{NameAr="اسم أخصائي التوظيف",NameEn="Recruiter Name (En)"} },
             {"RecruiterNameEn",new CustomExportColum{NameAr="اسم أخصائي التوظيف",NameEn="Recruiter Name(Ar)"} },

             {"EndDatePosting",new CustomExportColum{NameAr="تاريخ نهاية النشر",NameEn="End Posting Date"} },

             };
        }
        #endregion

        #region AppsInBusinessLineApprovalStage
        public static Dictionary<int, CustomExportColumDBDictionary> GetAppsInBusinessLineApprovalStageExportDBDictionary()
        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
            {

                {1,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.Code as JobCode"}},
                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEn as JobTitleEn"}},
                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAr as JobTitleAr"}},
                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy.SectorEn as SectorEn"}},
                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAr as SectorAr"}},

                {6,new CustomExportColumDBDictionary {ColumName="CurrentGeneralDepartmentEn",QueryName="GeneralDepartmentEn as CurrentGeneralDepartmentEn"}},
                {7,new CustomExportColumDBDictionary {ColumName="CurrentGeneralDepartmentAr",QueryName="GeneralDepartmentAr as CurrentGeneralDepartmentAr"}},

                {8,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentEn",QueryName="JobVacancy.GeneralDepartmentEn as GeneralDepartmentEn"}},
                {9,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentAr",QueryName="JobVacancy.GeneralDepartmentAr as GeneralDepartmentAr"}},

                {10,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEn as LocationEn"}},
                {11,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAr as LocationAr"}},

                {12,new CustomExportColumDBDictionary {ColumName="SlaStatusEN",QueryName="JobVacancy.SlaStatusEN as SlaStatusEN"}},
                {13,new CustomExportColumDBDictionary {ColumName="SlaStatusAR",QueryName="JobVacancy.SlaStatusAR as SlaStatusAR"}},

                {14,new CustomExportColumDBDictionary {ColumName="CurrentSectorEn",QueryName="SectorEn as CurrentSectorEn"}},
                {15,new CustomExportColumDBDictionary  {ColumName="CurrentSectorAr",QueryName="SectorAr as CurrentSectorAr"}},
                {16,new CustomExportColumDBDictionary {ColumName="CurrentLocationEn",QueryName="LocationEn as CurrentLocationEn"}},
                {17,new CustomExportColumDBDictionary {ColumName="CurrentLocationAr",QueryName="LocationAr as CurrentLocationAr"}},

                {18,new CustomExportColumDBDictionary  {ColumName="CreatedDate",QueryName="CreatedDate"}},

               // {19,new CustomExportColumDBDictionary  {ColumName="ApproverNameEn",QueryName="ApproverNameEn"}},
               // {20,new CustomExportColumDBDictionary  {ColumName="ApproverNameAr",QueryName="ApproverNameAr"}},

            };

            return CustomExportDBDictionary;
        }

        public static Dictionary<string, CustomExportColum> GetAppsInBusinessLineApprovalStageExportHeadersDictionary()
        {
            return new Dictionary<string, CustomExportColum> {
             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },
             {"JobTitleEn",new CustomExportColum{NameAr="المنصب الحالي انجليزى",NameEn="Position Title(En)"} },
             {"JobTitleAr",new CustomExportColum{NameAr="المنصب الحالي عربي",NameEn="Position Title(Ar)"} },
             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة الحالية انجليزى",NameEn="Current Sector / Deputyship(En)"} },
             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },
             {"LocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn=" Location(En)"} },
             {"LocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn=" Location(Ar)"} },

             {"GeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة انجليزى",NameEn=" General Department(En)"} },
             {"GeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة عربي",NameEn=" General Department(Ar)"} },

             {"CurrentGeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة الحالية انجليزى",NameEn="Current General Department(En)"} },
             {"CurrentGeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة الحالية عربي",NameEn="Current General Department(Ar)"} },


             {"CurrentSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },
             {"CurrentSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },
             {"CurrentLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },

             {"CreatedDate",new CustomExportColum{NameAr="تاريخ بداية النشر",NameEn="Start Posting Date"} },

             {"SlaStatusEN",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(En)"} },
             {"SlaStatusAR",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(Ar)"} },

             //{"ApproverNameEn",new CustomExportColum{NameAr="اسم الموافق",NameEn="ApproverName(En) "} },
            // {"ApproverNameAr",new CustomExportColum{NameAr="اسم الموافق",NameEn="ApproverName (Ar)"} },
 
             };
        }
        #endregion


        #region AppsInSecurityClearanceStage
        public static Dictionary<int, CustomExportColumDBDictionary> GetAppsInSecurityClearanceStageExportDBDictionary()
        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
            {
                {1,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.Code as JobCode"}},
                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEn as JobTitleEn"}},
                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAr as JobTitleAr"}},
                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy.SectorEn as SectorEn"}},
                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAr as SectorAr"}},
                {6,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEn as LocationEn"}},
                {7,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAr as LocationAr"}},

                {8,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentEn",QueryName="JobVacancy.GeneralDepartmentEn as GeneralDepartmentEn"}},
                {9,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentAr",QueryName="JobVacancy.GeneralDepartmentAr as GeneralDepartmentAr"}},


                {10,new CustomExportColumDBDictionary {ColumName="DepartmentEn",QueryName="JobVacancy.DepartmentEn as DepartmentEn"}},
                {11,new CustomExportColumDBDictionary {ColumName="DepartmentAr",QueryName="JobVacancy.DepartmentAr as DepartmentAr"}},
                
                {12,new CustomExportColumDBDictionary {ColumName="SlaStatusEN",QueryName="JobVacancy.SlaStatusEN as SlaStatusEN"}},
                {13,new CustomExportColumDBDictionary {ColumName="SlaStatusAR",QueryName="JobVacancy.SlaStatusAR as SlaStatusAR"}},

                {14,new CustomExportColumDBDictionary {ColumName="RecruiterNameEn",QueryName="JobVacancy.RecruiterNameEn as RecruiterNameEn"}},
                {15,new CustomExportColumDBDictionary {ColumName="RecruiterNameAr",QueryName="JobVacancy.RecruiterNameAr as RecruiterNameAr"}},
                
                {16,new CustomExportColumDBDictionary {ColumName="EndDatePosting",QueryName="JobVacancy.EndDatePosting as EndDatePosting"}},

                {17,new CustomExportColumDBDictionary  {ColumName="CreatedDate",QueryName="CreatedDate"}},

              //  {18,new CustomExportColumDBDictionary  {ColumName="ApproverNameEn",QueryName="ApproverNameEn"}},
               // {19,new CustomExportColumDBDictionary  {ColumName="ApproverNameAr",QueryName="ApproverNameAr"}},

                {18,new CustomExportColumDBDictionary {ColumName="EmployeeCode",QueryName="EmployeeCode"}},
                {19,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},
                {20,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},

                {21,new CustomExportColumDBDictionary {ColumName="CurrentSectorEn",QueryName="SectorEn as CurrentSectorEn"}},
                {22,new CustomExportColumDBDictionary  {ColumName="CurrentSectorAr",QueryName="SectorAr as CurrentSectorAr"}},
                {23,new CustomExportColumDBDictionary {ColumName="CurrentLocationEn",QueryName="LocationEn as CurrentLocationEn"}},
                {24,new CustomExportColumDBDictionary {ColumName="CurrentLocationAr",QueryName="LocationAr as CurrentLocationAr"}},

                {25,new CustomExportColumDBDictionary {ColumName="CurrentGeneralDepartmentEn",QueryName="GeneralDepartmentEn as CurrentGeneralDepartmentEn"}},
                {26,new CustomExportColumDBDictionary {ColumName="CurrentGeneralDepartmentAr",QueryName="GeneralDepartmentAr as CurrentGeneralDepartmentAr"}},

            };

            return CustomExportDBDictionary;
        }

        public static Dictionary<string, CustomExportColum> GetAppsInSecurityClearanceStageExportHeadersDictionary()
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
             {"LocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn=" Location(En)"} },
             {"LocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn=" Location(Ar)"} },

             {"GeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة انجليزى",NameEn=" General Department(En)"} },
             {"GeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة عربي",NameEn=" General Department(Ar)"} },

             {"CurrentGeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة الحالية انجليزى",NameEn="Current General Department(En)"} },
             {"CurrentGeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة الحالية عربي",NameEn="Current General Department(Ar)"} },

             {"DepartmentAr",new CustomExportColum{NameAr="الإدارة الحالية انجليزى",NameEn="Department(En)"} },
             {"DepartmentEn",new CustomExportColum{NameAr="الإدارة الحالية عربي",NameEn="Department(Ar)"} },
             {"CurrentSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },
             {"CurrentSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },
             {"CurrentLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },
             {"CreatedDate",new CustomExportColum{NameAr="تاريخ بداية النشر",NameEn="Start Posting Date"} },

             {"SlaStatusEN",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(En)"} },
             {"SlaStatusAR",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(Ar)"} },
             {"RecruiterNameAr",new CustomExportColum{NameAr="اسم أخصائي التوظيف",NameEn="Recruiter Name (En)"} },
             {"RecruiterNameEn",new CustomExportColum{NameAr="اسم أخصائي التوظيف",NameEn="Recruiter Name(Ar)"} },
             {"EndDatePosting",new CustomExportColum{NameAr="تاريخ نهاية النشر",NameEn="End Posting Date"} },

             //{"ApproverNameEn",new CustomExportColum{NameAr="اسم الموافق",NameEn="ApproverName(En) "} },
             //{"ApproverNameAr",new CustomExportColum{NameAr="اسم الموافق",NameEn="ApproverName (Ar)"} },

             };
        }
        #endregion


        #region ApproversNameAppsInFinalApprovalStage
        public static Dictionary<int, CustomExportColumDBDictionary> GetApproversNameAppsInFinalApprovalStageExportDBDictionary()
        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
            {
                {1,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.Code as JobCode"}},
                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEn as JobTitleEn"}},
                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAr as JobTitleAr"}},
                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy.SectorEn as SectorEn"}},
                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAr as SectorAr"}},
                {6,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentEn",QueryName="JobVacancy.GeneralDepartmentEn as GeneralDepartmentEn"}},
                {7,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentAr",QueryName="JobVacancy.GeneralDepartmentAr as GeneralDepartmentAr"}},
                {8,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEn as LocationEn"}},
                {9,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAr as LocationAr"}},
                {10,new CustomExportColumDBDictionary {ColumName="DepartmentEn",QueryName="JobVacancy.DepartmentEn as DepartmentEn"}},
                {11,new CustomExportColumDBDictionary {ColumName="DepartmentAr",QueryName="JobVacancy.DepartmentAr as DepartmentAr"}},


                {12,new CustomExportColumDBDictionary {ColumName="SlaStatusEN",QueryName="JobVacancy.SlaStatusEN as SlaStatusEN"}},
                {13,new CustomExportColumDBDictionary {ColumName="SlaStatusAR",QueryName="JobVacancy.SlaStatusAR as SlaStatusAR"}},
                {14,new CustomExportColumDBDictionary {ColumName="RecruiterNameEn",QueryName="JobVacancy.RecruiterNameEn as RecruiterNameEn"}},
                {15,new CustomExportColumDBDictionary {ColumName="RecruiterNameAr",QueryName="JobVacancy.RecruiterNameAr as RecruiterNameAr"}},
                {16,new CustomExportColumDBDictionary {ColumName="EndDatePosting",QueryName="JobVacancy.EndDatePosting as EndDatePosting"}},
                {17,new CustomExportColumDBDictionary  {ColumName="CreatedDate",QueryName="CreatedDate"}},

                {18,new CustomExportColumDBDictionary {ColumName="EmployeeCode",QueryName="EmployeeCode"}},
                {19,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},
                {20,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},

                {21,new CustomExportColumDBDictionary {ColumName="CurrentSectorEn",QueryName="SectorEn as CurrentSectorEn"}},
                {22,new CustomExportColumDBDictionary  {ColumName="CurrentSectorAr",QueryName="SectorAr as CurrentSectorAr"}},
                {23,new CustomExportColumDBDictionary {ColumName="CurrentLocationEn",QueryName="LocationEn as CurrentLocationEn"}},
                {24,new CustomExportColumDBDictionary {ColumName="CurrentLocationAr",QueryName="LocationAr as CurrentLocationAr"}},

                {25,new CustomExportColumDBDictionary {ColumName="CurrentGeneralDepartmentEn",QueryName="GeneralDepartmentEn as CurrentGeneralDepartmentEn"}},
                {26,new CustomExportColumDBDictionary {ColumName="CurrentGeneralDepartmentAr",QueryName="GeneralDepartmentAr as CurrentGeneralDepartmentAr"}},


               // {17,new CustomExportColumDBDictionary  {ColumName="CreatedDate",QueryName="CreatedDate"}},

               // {18,new CustomExportColumDBDictionary  {ColumName="ApproverNameEn",QueryName="ApproverNameEn"}},
               // {19,new CustomExportColumDBDictionary  {ColumName="ApproverNameAr",QueryName="ApproverNameAr"}},

            };

            return CustomExportDBDictionary;
        }

        public static Dictionary<string, CustomExportColum> GetApproversNameAppsInFinalApprovalStageExportHeadersDictionary()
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
             {"LocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn=" Location(En)"} },
             {"LocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn=" Location(Ar)"} },

             {"CurrentSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },
             {"CurrentSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },
             {"CurrentLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },
             //{"CreatedDate",new CustomExportColum{NameAr="تاريخ بداية النشر",NameEn="Start Posting Date"} },

             {"SlaStatusEN",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(En)"} },
             {"SlaStatusAR",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(Ar)"} },

           //  {"ApproverNameEn",new CustomExportColum{NameAr="اسم الموافق",NameEn="ApproverName(En) "} },
           //  {"ApproverNameAr",new CustomExportColum{NameAr="اسم الموافق",NameEn="ApproverName (Ar)"} },

             {"GeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة انجليزى",NameEn=" General Department(En)"} },
             {"GeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة عربي",NameEn=" General Department(Ar)"} },


             {"CurrentGeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة الحالية انجليزى",NameEn="Current General Department(En)"} },
             {"CurrentGeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة الحالية عربي",NameEn="Current General Department(Ar)"} },

             };
        }
        #endregion

        #region AppsInCompensationStage
        public static Dictionary<int, CustomExportColumDBDictionary> GetAppsInCompensationStageExportDBDictionary()
        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
            {
                {1,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.Code as JobCode"}},
                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEn as JobTitleEn"}},
                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAr as JobTitleAr"}},
                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy.SectorEn as SectorEn"}},
                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAr as SectorAr"}},
                {6,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEn as LocationEn"}},
                {7,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAr as LocationAr"}},

                {8,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentEn",QueryName="JobVacancy.GeneralDepartmentEn as GeneralDepartmentEn"}},
                {9,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentAr",QueryName="JobVacancy.GeneralDepartmentAr as GeneralDepartmentAr"}},


                {10,new CustomExportColumDBDictionary {ColumName="SlaStatusEN",QueryName="JobVacancy.SlaStatusEN as SlaStatusEN"}},
                {11,new CustomExportColumDBDictionary {ColumName="SlaStatusAR",QueryName="JobVacancy.SlaStatusAR as SlaStatusAR"}},

                {12,new CustomExportColumDBDictionary {ColumName="EmployeeCode",QueryName="EmployeeCode"}},
                {13,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},
                {14,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},

                {15,new CustomExportColumDBDictionary {ColumName="CurrentSectorEn",QueryName="SectorEn as CurrentSectorEn"}},
                {16,new CustomExportColumDBDictionary  {ColumName="CurrentSectorAr",QueryName="SectorAr as CurrentSectorAr"}},
                {17,new CustomExportColumDBDictionary {ColumName="CurrentLocationEn",QueryName="LocationEn as CurrentLocationEn"}},
                {18,new CustomExportColumDBDictionary {ColumName="CurrentLocationAr",QueryName="LocationAr as CurrentLocationAr"}},

                {19,new CustomExportColumDBDictionary {ColumName="CurrentGeneralDepartmentEn",QueryName="GeneralDepartmentEn as CurrentGeneralDepartmentEn"}},
                {20,new CustomExportColumDBDictionary {ColumName="CurrentGeneralDepartmentAr",QueryName="GeneralDepartmentAr as CurrentGeneralDepartmentAr"}},


               // {17,new CustomExportColumDBDictionary  {ColumName="CreatedDate",QueryName="CreatedDate"}},

               // {18,new CustomExportColumDBDictionary  {ColumName="ApproverNameEn",QueryName="ApproverNameEn"}},
               // {19,new CustomExportColumDBDictionary  {ColumName="ApproverNameAr",QueryName="ApproverNameAr"}},

            };

            return CustomExportDBDictionary;
        }

        public static Dictionary<string, CustomExportColum> GetAppsInCompensationStageExportHeadersDictionary()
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
             {"LocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn=" Location(En)"} },
             {"LocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn=" Location(Ar)"} },

             {"CurrentSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },
             {"CurrentSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },
             {"CurrentLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },
             //{"CreatedDate",new CustomExportColum{NameAr="تاريخ بداية النشر",NameEn="Start Posting Date"} },

             {"SlaStatusEN",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(En)"} },
             {"SlaStatusAR",new CustomExportColum{NameAr="حالة",NameEn="SLA Status(Ar)"} },

           //  {"ApproverNameEn",new CustomExportColum{NameAr="اسم الموافق",NameEn="ApproverName(En) "} },
           //  {"ApproverNameAr",new CustomExportColum{NameAr="اسم الموافق",NameEn="ApproverName (Ar)"} },

             {"GeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة انجليزى",NameEn=" General Department(En)"} },
             {"GeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة عربي",NameEn=" General Department(Ar)"} },


             {"CurrentGeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة الحالية انجليزى",NameEn="Current General Department(En)"} },
             {"CurrentGeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة الحالية عربي",NameEn="Current General Department(Ar)"} },

             };
        }
        #endregion


    }
}
