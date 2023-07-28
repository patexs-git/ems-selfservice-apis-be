using DocumentFormat.OpenXml.ExtendedProperties;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Helpers.EMS.CustomExport.OverviewDashboard
{
    public class OverviewDashboardCustomData
    {

        #region NumOfApplications

        public static Dictionary<int, CustomExportColumDBDictionary> GetAppNumberCustomExportDBDictionary()

        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
            {

                {1,new CustomExportColumDBDictionary {ColumName="EmployeeCode",QueryName="EmployeeCode"}},

                {2,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},

                {3,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},

                {4,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.JobTitleCode as JobCode"}},

                {5,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEN as JobTitleEn"}},

                {6,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAR as JobTitleAr"}},

                {7,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy. SectorEN as SectorEn"}},

                {8,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAR as SectorAr"}},

                {9,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEN as LocationEn"}},

                {10,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAR as LocationAr"}},

                {11,new CustomExportColumDBDictionary {ColumName="CurrenSectorEn",QueryName="SectorEn as CurrenSectorEn"}},

                {12,new CustomExportColumDBDictionary  {ColumName="CurrentSectorAr",QueryName="SectorAr as CurrentSectorAr"}},

                {13,new CustomExportColumDBDictionary {ColumName="CurrentLocationEn",QueryName="LocationEn as CurrentLocationEn"}},

                {14,new CustomExportColumDBDictionary {ColumName="CurrentLocationAr",QueryName="LocationAr as CurrentLocationAr"}},



                {15,new CustomExportColumDBDictionary  {ColumName="JobAppCreatedDate",QueryName="CreatedDate as JobAppCreatedDate"}},

                {16,new CustomExportColumDBDictionary {ColumName="JobVacEndingPostingDate",QueryName="JobVacancy.EndDatePosting as JobVacEndingPostingDate"}},

                {17,new CustomExportColumDBDictionary {ColumName="RequestStatusEn",QueryName="RequestStatus.NameEn as RequestStatusEn"}},

                {18,new CustomExportColumDBDictionary {ColumName="RequestStatusAr",QueryName="RequestStatus.NameAr as RequestStatusAr"}},

        };

            return CustomExportDBDictionary;

        }



        public static Dictionary<string, CustomExportColum> GetNumOfAppCustomExportHeadersDictionary()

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


             {"CurrenSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },

             {"CurrentSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },



             {"CurrentLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },

             {"CurrentLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },


             {"JobAppCreatedDate",new CustomExportColum{NameAr="تاريخ بداية النشر",NameEn="Start Posting Date"} },

             {"JobVacEndingPostingDate",new CustomExportColum{NameAr="تاريخ نهاية النشر",NameEn="End Posting Date"} },

             {"RequestStatusEn",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

             {"RequestStatusAr",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

            };

        }

        #endregion



        #region AppAvgTimeOfServiceInZatca

        public static Dictionary<int, CustomExportColumDBDictionary> GetAppAvgTimeOfServiceInZatcaCustomExportDBDictionary()

        {

            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>

            {

                {1,new CustomExportColumDBDictionary {ColumName="EmployeeCode",QueryName="EmployeeCode"}},

                {2,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},

                {3,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},


                {4,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorEn",QueryName="EmployeeProfile.SectorEN as CurrentEmployeeSectorEn"}},

                {5,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorAr",QueryName="EmployeeProfile.SectorAR as CurrentEmployeeSectorAr"}},

                {6,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationEn",QueryName="EmployeeProfile.LocationEn as CurrentEmployeeLocationEn"}},

                {7,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationAr",QueryName="EmployeeProfile.LocationAr as CurrentEmployeeLocationAr"}},

                {8,new CustomExportColumDBDictionary {ColumName="JobApplicationCreatedDate",QueryName="EmployeeProfile.CreatedDate as JobApplicationCreatedDate"}},

                {9,new CustomExportColumDBDictionary {ColumName="TimeOfServiceInZatca",QueryName="CreatedDate.Year-(src.EmployeeProfile.HiringDate.Year) as TimeOfServiceInZatca"}},


                {10,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.JobTitleCode as JobCode"}},

                {11,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEN as JobTitleEn"}},

                {12,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAR as JobTitleAr"}},

                {13,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy.SectorEN as SectorEn"}},

                {14,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAR as SectorAr"}},

                {15,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEN as LocationEn"}},

                {16,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAR as LocationAr"}},

                {17,new CustomExportColumDBDictionary {ColumName="RequestStatusEn",QueryName="RequestStatus.NameEn as RequestStatusEn"}},

                {18,new CustomExportColumDBDictionary {ColumName="RequestStatusAr",QueryName="RequestStatus.NameAr as RequestStatusAr"}},

            };

            return CustomExportDBDictionary;

        }



        public static Dictionary<string, CustomExportColum> GetAppAvgTimeOfServiceInZatcaCustomExportHeadersDictionary()

        {

            return new Dictionary<string, CustomExportColum> {

             {"EmployeeCode",new CustomExportColum{NameAr="كود الوظيفة",NameEn="Job Cod"} },

             {"EmployeeNameEn",new CustomExportColum{NameAr=" الموظف",NameEn="Employee(En)"} },

             {"EmployeeNameAr",new CustomExportColum{NameAr="المنصب الحالي (عربى)",NameEn="Employee(Ar)"} },

             {"CurrentEmployeeSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },

             {"CurrentEmployeeSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentEmployeeLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },

             {"CurrentEmployeeLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },

             {"JobApplicationCreatedDate",new CustomExportColum{NameAr="تاريخ التقديم",NameEn="Date of application"} },

             {"TimeOfServiceInZatca",new CustomExportColum{NameAr=" وقت الخدمة في الهيئه",NameEn="Time of service in Zatca"} },



             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },

             {"JobTitleEn",new CustomExportColum{NameAr="المنصب انجليزى",NameEn="Position Title(En)"} },

             {"JobTitleAr",new CustomExportColum{NameAr="المنصب عربي",NameEn="Position Title(Ar)"} },



             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn=" Sector / Deputyship(En)"} },

             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة عربي",NameEn=" Sector / Deputyship(Ar)"} },



             {"LocationEn",new CustomExportColum{NameAr="الموقع انجليزي",NameEn=" Location(En)"} },

             {"LocationAr",new CustomExportColum{NameAr="الموقع عربي",NameEn=" Location(Ar)"} },


             {"RequestStatusEn",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

             {"RequestStatusAr",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },


            };

        }

        #endregion


        #region ApplicantsAverageYearsOfExperience

        public static Dictionary<int, CustomExportColumDBDictionary> GetAppAvgYearsOfExperienceCustomExportDBDictionary()

        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>
            {
                {1,new CustomExportColumDBDictionary {ColumName="EmployeeCode",QueryName="EmployeeCode"}},

                {2,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},

                {3,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},


                {4,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorEn",QueryName="EmployeeProfile.SectorEn as CurrentEmployeeSectorEn"}},

                {5,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorAr",QueryName="EmployeeProfile.SectorAr as CurrentEmployeeSectorAr"}},

                {6,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationEn",QueryName="EmployeeProfile.LocationEn as CurrentEmployeeLocationEn"}},

                {7,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationAr",QueryName="EmployeeProfile.LocationAr as CurrentEmployeeLocationAr"}},


                {8,new CustomExportColumDBDictionary {ColumName="JobApplicationCreatedDate",QueryName="CreatedDate as JobApplicationCreatedDate"}},

                {9,new CustomExportColumDBDictionary {ColumName="Yearsofexperience",QueryName="EmployeeProfile.Yearsofexperience as Yearsofexperience"}},


                 {10,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.JobTitleCode as JobCode"}},

                {11,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEN as JobTitleEn"}},

                {12,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAR as JobTitleAr"}},

                {13,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy.SectorEN as SectorEn"}},

                {14,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAR as SectorAr"}},

                {15,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEN as LocationEn"}},

                {16,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAR as LocationAr"}},

                {17,new CustomExportColumDBDictionary {ColumName="RequestStatusEn",QueryName="RequestStatus.NameEn as RequestStatusEn"}},

                {18,new CustomExportColumDBDictionary {ColumName="RequestStatusAr",QueryName="RequestStatus.NameAr as RequestStatusAr"}},

            };

            return CustomExportDBDictionary;

        }


        public static Dictionary<string, CustomExportColum> GetAppAvgYearsOfExperienceCustomExportHeadersDictionary()

        {

            return new Dictionary<string, CustomExportColum> {

             {"EmployeeCode",new CustomExportColum{NameAr="كود الوظيفة",NameEn="Job Cod"} },

             {"EmployeeNameEn",new CustomExportColum{NameAr=" الموظف",NameEn="Employee(En)"} },

             {"EmployeeNameAr",new CustomExportColum{NameAr="المنصب الحالي (عربى)",NameEn="Employee(Ar)"} },

             {"CurrentEmployeeSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },

             {"CurrentEmployeeSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentEmployeeLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },

             {"CurrentEmployeeLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },


             {"JobApplicationCreatedDate",new CustomExportColum{NameAr="تاريخ التقديم",NameEn="Date of application"} },

             {"Yearsofexperience",new CustomExportColum{NameAr=" سنوات من الخبرة",NameEn="Years of experience"} },

             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },

             {"JobTitleEn",new CustomExportColum{NameAr="المنصب انجليزى",NameEn="Position Title(En)"} },

             {"JobTitleAr",new CustomExportColum{NameAr="المنصب عربي",NameEn="Position Title(Ar)"} },

             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn=" Sector / Deputyship(En)"} },

             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة عربي",NameEn=" Sector / Deputyship(Ar)"} },

             {"LocationEn",new CustomExportColum{NameAr="الموقع انجليزي",NameEn=" Location(En)"} },

             {"LocationAr",new CustomExportColum{NameAr="الموقع عربي",NameEn=" Location(Ar)"} },

             {"RequestStatus",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

             {"RequestStatusEn",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

             {"RequestStatusAr",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },



            };

        }

        #endregion



        #region AverageTimeOfClosingPositions

        public static Dictionary<int, CustomExportColumDBDictionary> GetAverageTimeOfClosingPositionsCustomExportDBDictionary()

        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>

            {

                {1,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobTitleCode as JobCode"}},

                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobTitleEN as JobTitleEn"}},

                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobTitleAR as JobTitleAr"}},

                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="SectorEN as SectorEn"}},

                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="SectorAR as SectorAr"}},

                {6,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="LocationEN as LocationEn"}},

                {7,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="LocationAR as LocationAr"}},

                {8,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentEn",QueryName="GeneralDepartmentEn"}},

                {9,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentAr",QueryName="GeneralDepartmentAr"}},

                {10,new CustomExportColumDBDictionary {ColumName="DepartmentAr",QueryName="DepartmentAr"}},

                {11,new CustomExportColumDBDictionary {ColumName="DepartmentEn",QueryName="DepartmentEn"}},


                {12,new CustomExportColumDBDictionary {ColumName="JobVacancyCloseDate",QueryName="ClosingDate as JobVacancyCloseDate"}},

                {13,new CustomExportColumDBDictionary {ColumName="TotalNumberOfDays",QueryName="(src.JobVacancy.Request.CreatedDate).Days as TotalNumberOfDays"}},


                {14,new CustomExportColumDBDictionary {ColumName="RequestStatusEn",QueryName="RequestStatus.NameEn as RequestStatusEn"}},

                {15,new CustomExportColumDBDictionary {ColumName="RequestStatusAr",QueryName="RequestStatus.NameAr as RequestStatusAr"}},

            };

            return CustomExportDBDictionary;

        }


        public static Dictionary<string, CustomExportColum> GetAverageTimeOfClosingPositionsCustomExportHeadersDictionary()

        {
            return new Dictionary<string, CustomExportColum> {
             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },

             {"JobTitleEn",new CustomExportColum{NameAr="المنصب انجليزى",NameEn="Position Title(En)"} },

             {"JobTitleAr",new CustomExportColum{NameAr="المنصب عربي",NameEn="Position Title(Ar)"} },

             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn=" Sector / Deputyship(En)"} },

             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة عربي",NameEn=" Sector / Deputyship(Ar)"} },

             {"LocationEn",new CustomExportColum{NameAr="الموقع انجليزي",NameEn=" Location(En)"} },

             {"LocationAr",new CustomExportColum{NameAr="الموقع عربي",NameEn=" Location(Ar)"} },

             {"GeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة الحالية انجليزى",NameEn="Current General Department(En)"} },

             {"GeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة الحالية عربي",NameEn="Current General Department(Ar)"} },

             {"DepartmentAr",new CustomExportColum{NameAr="الإدارة الحالية انجليزى",NameEn="Department(En)"} },

             {"DepartmentEn",new CustomExportColum{NameAr="الإدارة الحالية عربي",NameEn="Department(Ar)"} },

             {"JobVacancyCloseDate",new CustomExportColum{NameAr="تاريخ الاغلاق",NameEn="Closing Date(En)"} },

             {"TotalNumberOfDays",new CustomExportColum{NameAr="إجمالى عدد الأيام ",NameEn="Total NO. Of Days"} },

             {"RequestStatusEn",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

             {"RequestStatusAr",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

            };

        }

        #endregion



        #region NumberOfPostedJobs

        public static Dictionary<int, CustomExportColumDBDictionary> GetNumberOfPostedJobsCustomExportDBDictionary()

        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>

            {
                {1,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobTitleCode as JobCode"}},

                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobTitleEN as JobTitleEn"}},

                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobTitleAR as JobTitleAr"}},

                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="SectorEN as SectorEn"}},

                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="SectorAR as SectorAr"}},

                {6,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="LocationEN as LocationEn"}},

                {7,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="LocationAR as LocationAr"}},

                {8,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentEn",QueryName="GeneralDepartmentEN as GeneralDepartmentEn"}},

                {9,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentAr",QueryName="GeneralDepartmentAR as GeneralDepartmentAr"}},

                {10,new CustomExportColumDBDictionary {ColumName="DepartmentAr",QueryName="  DepartmentAR as DepartmentAr"}},

                {11,new CustomExportColumDBDictionary {ColumName="DepartmentEn",QueryName=" DepartmentEN as DepartmentEn"}},

                {12,new CustomExportColumDBDictionary {ColumName="PostingStatusAr",QueryName=" PostingStatusAR as PostingStatusAr"}},

                {13,new CustomExportColumDBDictionary {ColumName="PostingStatusEn",QueryName=" PostingStatusEN as PostingStatusEn"}},

                {14,new CustomExportColumDBDictionary  {ColumName="StartDatePosting",QueryName="StartDatePosting"}},

                {15,new CustomExportColumDBDictionary {ColumName="EndDatePosting",QueryName="EndDatePosting"}},

                {16,new CustomExportColumDBDictionary {ColumName="RequestStatusEn",QueryName="RequestStatus.NameEn as RequestStatusEn"}},

                {17,new CustomExportColumDBDictionary {ColumName="RequestStatusAr",QueryName="RequestStatus.NameAr as RequestStatusAr"}},

        };

            return CustomExportDBDictionary;

        }


        public static Dictionary<string, CustomExportColum> GetNumberOfPostedJobsCustomExportHeadersDictionary()

        {

            return new Dictionary<string, CustomExportColum> {

             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },

             {"JobTitleEn",new CustomExportColum{NameAr="المنصب انجليزى",NameEn="Position Title(En)"} },

             {"JobTitleAr",new CustomExportColum{NameAr="المنصب عربي",NameEn="Position Title(Ar)"} },

             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn=" Sector / Deputyship(En)"} },

             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة عربي",NameEn=" Sector / Deputyship(Ar)"} },

             {"LocationEn",new CustomExportColum{NameAr="الموقع انجليزي",NameEn=" Location(En)"} },

             {"LocationAr",new CustomExportColum{NameAr="الموقع عربي",NameEn=" Location(Ar)"} },

             {"GeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة الحالية انجليزى",NameEn="Current General Department(En)"} },

             {"GeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة الحالية عربي",NameEn="Current General Department(Ar)"} },

             {"DepartmentAr",new CustomExportColum{NameAr="الإدارة الحالية انجليزى",NameEn="Department(En)"} },

             {"DepartmentEn",new CustomExportColum{NameAr="الإدارة الحالية عربي",NameEn="Department(Ar)"} },

             {"PostingStatusAr",new CustomExportColum{NameAr="حالة النشر  انجليزى",NameEn="Posting Status(En)"} },

             {"PostingStatusEn",new CustomExportColum{NameAr="حالة النشر عربي",NameEn="Posting Status(Ar)"} },


             {"StartDatePosting",new CustomExportColum{NameAr="تاريخ بداية النشر",NameEn="Start Posting Date"} },

             {"EndDatePosting",new CustomExportColum{NameAr="تاريخ نهاية النشر",NameEn="End Posting Date"} },

             {"RequestStatus",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

            };

        }

        #endregion



        #region NumberOfPositionsClosed

        public static Dictionary<int, CustomExportColumDBDictionary> GetNumberOfPositionsClosedExportDBDictionary()

        {

            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>

            {

                {1,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobTitleCode as JobCode"}},

                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobTitleEN as JobTitleEn"}},

                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobTitleAR as JobTitleAr"}},

                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="SectorEN as SectorEn"}},

                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="SectorAR as SectorAr"}},

                {6,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="LocationEN as LocationEn"}},

                {7,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="LocationAR as LocationAr"}},

                {8,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentEn",QueryName="GeneralDepartmentEN as GeneralDepartmentEn"}},

                {9,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentAr",QueryName="GeneralDepartmentAR as GeneralDepartmentAr"}},

                {10,new CustomExportColumDBDictionary {ColumName="DepartmentAr",QueryName="  DepartmentAR as DepartmentAr"}},

                {11,new CustomExportColumDBDictionary {ColumName="DepartmentEn",QueryName=" DepartmentEN as DepartmentEn"}},

                {12,new CustomExportColumDBDictionary {ColumName="JobVacancyCloseDate",QueryName="ClosingDate"}},

                {13,new CustomExportColumDBDictionary {ColumName="RequestStatusEn",QueryName="RequestStatus.NameEn as RequestStatusEn"}},

                {14,new CustomExportColumDBDictionary {ColumName="RequestStatusAr",QueryName="RequestStatus.NameAr as RequestStatusAr"}},


        };

            return CustomExportDBDictionary;

        }



        public static Dictionary<string, CustomExportColum> GetNumberOfPositionsClosedExportHeadersDictionary()

        {

            return new Dictionary<string, CustomExportColum> {

             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },

             {"JobTitleEn",new CustomExportColum{NameAr="المنصب انجليزى",NameEn="Position Title(En)"} },

             {"JobTitleAr",new CustomExportColum{NameAr="المنصب عربي",NameEn="Position Title(Ar)"} },

             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn=" Sector / Deputyship(En)"} },

             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة عربي",NameEn=" Sector / Deputyship(Ar)"} },

             {"LocationEn",new CustomExportColum{NameAr="الموقع انجليزي",NameEn=" Location(En)"} },

             {"LocationAr",new CustomExportColum{NameAr="الموقع عربي",NameEn=" Location(Ar)"} },

             {"GeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة الحالية انجليزى",NameEn="Current General Department(En)"} },

             {"GeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة الحالية عربي",NameEn="Current General Department(Ar)"} },

             {"DepartmentAr",new CustomExportColum{NameAr="الإدارة الحالية انجليزى",NameEn="Department(En)"} },

             {"DepartmentEn",new CustomExportColum{NameAr="الإدارة الحالية عربي",NameEn="Department(Ar)"} },

             {"JobVacancyCloseDate",new CustomExportColum{NameAr="تاريخ الاغلاق",NameEn="Closing Date(En)"} },

             {"RequestStatusEn",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

             {"RequestStatusAr",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

            };

        }

        #endregion





        #region NumberOfPositionsFilledUsingJobPosting

        public static Dictionary<int, CustomExportColumDBDictionary> GetNumOfPositionsFilledUsingJobPostingExportDBDictionary()

        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>

            {

                {1,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.JobTitleCode as JobCode"}},

                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEN as JobTitleEn"}},

                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAR as JobTitleAr"}},

                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy. SectorEN as SectorEn"}},

                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAR as SectorAr"}},

                {6,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEN as LocationEn"}},

                {7,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAR as LocationAr"}},


                {8,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentEn",QueryName="JobVacancy.GeneralDepartmentEN as GeneralDepartmentEn"}},

                {9,new CustomExportColumDBDictionary {ColumName="GeneralDepartmentAr",QueryName="JobVacancy.GeneralDepartmentAR as GeneralDepartmentAr"}},

                {10,new CustomExportColumDBDictionary {ColumName="DepartmentAr",QueryName="JobVacancy.DepartmentAR as DepartmentAr"}},

                {11,new CustomExportColumDBDictionary {ColumName="DepartmentEn",QueryName="JobVacancy.DepartmentEN as DepartmentEn"}},

                {12,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},

                {13,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},

                {14,new CustomExportColumDBDictionary {ColumName="PreviousEmployeeSectorEn",QueryName="EmployeeProfile.PreviousSectorEN as PreviousEmployeeSectorEn"}},

                {15,new CustomExportColumDBDictionary {ColumName="PreviousEmployeeSectorAr",QueryName="EmployeeProfile.PreviousSectorAR as PreviousEmployeeSectorAr"}},

                {16,new CustomExportColumDBDictionary {ColumName="PreviousEmployeeLocationEn",QueryName="EmployeeProfile.PreviousLocationEN as PreviousEmployeeLocationEn"}},

                {17,new CustomExportColumDBDictionary {ColumName="PreviousEmployeeLocationAr",QueryName="EmployeeProfile.PreviousLocationAR as PreviousEmployeeLocationAr"}},

                {18,new CustomExportColumDBDictionary {ColumName="PreviousJobTitleEn",QueryName="EmployeeProfile.PreviousPositionEN as PreviousJobTitleEn"}},

                {20,new CustomExportColumDBDictionary {ColumName="PreviousJobTitleAr",QueryName="EmployeeProfile.PreviousPositionAR as PreviousJobTitleAr"}},



                {21,new CustomExportColumDBDictionary {ColumName="EffectiveDate",QueryName="JobVacancy.EffectiveDate as EffectiveDate"}},

                {22,new CustomExportColumDBDictionary {ColumName="RequestStatusEn",QueryName="RequestStatus.NameEn as RequestStatusEn"}},

                {23,new CustomExportColumDBDictionary {ColumName="RequestStatusAr",QueryName="RequestStatus.NameAr as RequestStatusAr"}},

        };

            return CustomExportDBDictionary;

        }



        public static Dictionary<string, CustomExportColum> GetNumOfPositionsFilledUsingJobPostingExportHeadersDictionary()

        {

            return new Dictionary<string, CustomExportColum> {

             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },

             {"JobTitleEn",new CustomExportColum{NameAr="المنصب انجليزى",NameEn="Position Title(En)"} },

             {"JobTitleAr",new CustomExportColum{NameAr="المنصب عربي",NameEn="Position Title(Ar)"} },

             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn=" Sector / Deputyship(En)"} },

             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة عربي",NameEn=" Sector / Deputyship(Ar)"} },

             {"LocationEn",new CustomExportColum{NameAr="الموقع انجليزي",NameEn=" Location(En)"} },

             {"LocationAr",new CustomExportColum{NameAr="الموقع عربي",NameEn=" Location(Ar)"} },

             {"GeneralDepartmentEn",new CustomExportColum{NameAr="الإدارة العامة الحالية انجليزى",NameEn="Current General Department(En)"} },

             {"GeneralDepartmentAr",new CustomExportColum{NameAr="الإدارة العامة الحالية عربي",NameEn="Current General Department(Ar)"} },

             {"DepartmentAr",new CustomExportColum{NameAr="الإدارة الحالية انجليزى",NameEn="Department(En)"} },

             {"DepartmentEn",new CustomExportColum{NameAr="الإدارة الحالية عربي",NameEn="Department(Ar)"} },



             {"EmployeeNameEn",new CustomExportColum{NameAr=" الموظف",NameEn="Employee(En)"} },

             {"EmployeeNameAr",new CustomExportColum{NameAr="الموظف",NameEn="Employee(Ar)"} },

             {"PreviousJobTitleEn",new CustomExportColum{NameAr="عنوان الوظيفة السابقة ",NameEn="Previous position(En)"} },

             {"PreviousJobTitleAr",new CustomExportColum{NameAr="عنوان الوظيفة السابقة ",NameEn="Previous position(Ar)"} },

             {"PreviousEmployeeSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة السابقة انجليزى",NameEn=" Previous Sector / Deputyship"} },

             {"PreviousEmployeeSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة السابقة عربي",NameEn=" Previous Sector / Deputyship"} },

             {"PreviousEmployeeLocationEn",new CustomExportColum{NameAr="الموقع السابق انجليزي",NameEn="Previous Location(En)"} },

             {"PreviousEmployeeLocationAr",new CustomExportColum{NameAr="الموقع السابق عربي",NameEn="Previous Location(Ar)"} },

             {"EffectiveDate",new CustomExportColum{NameAr="تاريخ النفاذ",NameEn="Effective Date(En)"} },

             {"RequestStatusEn",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

             {"RequestStatusAr",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

            };

        }

        #endregion



        #region TotalNumberOfAppPerCurrentSector

        public static Dictionary<int, CustomExportColumDBDictionary> GetTotalNumOfAppPerCurrentSectorCustomExportDBDictionary()

        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>

            {

               {1,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.JobTitleCode as JobCode"}},

                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEN as JobTitleEn"}},

                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAR as JobTitleAr"}},

                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy. SectorEN as SectorEn"}},

                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAR as SectorAr"}},

                {6,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEN as LocationEn"}},

                {7,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAR as LocationAr"}},

                {8,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},

                {9,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},

                {10,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorEn",QueryName="SectorEn as CurrentEmployeeSectorEn"}},

                {11,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorAr",QueryName="SectorAr as CurrentEmployeeSectorAr"}},

                {12,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationEn",QueryName="LocationEn as CurrentEmployeeLocationEn"}},

                {13,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationAr",QueryName="LocationAr as CurrentEmployeeLocationAr"}},

                {14,new CustomExportColumDBDictionary {ColumName="JobApplicationCreatedDate",QueryName="CreatedDate as JobApplicationCreatedDate"}},

                {15,new CustomExportColumDBDictionary {ColumName="RequestStatusEn",QueryName="RequestStatus.NameEn as RequestStatusEn"}},

                {16,new CustomExportColumDBDictionary {ColumName="RequestStatusAr",QueryName="RequestStatus.NameAr as RequestStatusAr"}},

            };

            return CustomExportDBDictionary;

        }



        public static Dictionary<string, CustomExportColum> GetTotalNumOfAppPerCurrentSectorCustomExportHeadersDictionary()

        {
            return new Dictionary<string, CustomExportColum> {

             {"EmployeeNameEn",new CustomExportColum{NameAr=" الموظف",NameEn="Employee(En)"} },

             {"EmployeeNameAr",new CustomExportColum{NameAr="المنصب الحالي (عربى)",NameEn="Employee(Ar)"} },

             {"CurrentEmployeeSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },

             {"CurrentEmployeeSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentEmployeeLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },

             {"CurrentEmployeeLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },

             {"JobApplicationCreatedDate",new CustomExportColum{NameAr="تاريخ التقديم",NameEn="Date of application"} },

             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },

             {"JobTitleEn",new CustomExportColum{NameAr="المنصب انجليزى",NameEn="Position Title(En)"} },

             {"JobTitleAr",new CustomExportColum{NameAr="المنصب عربي",NameEn="Position Title(Ar)"} },


             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn=" Sector / Deputyship(En)"} },

             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة عربي",NameEn=" Sector / Deputyship(Ar)"} },


             {"LocationEn",new CustomExportColum{NameAr="الموقع انجليزي",NameEn=" Location(En)"} },

             {"LocationAr",new CustomExportColum{NameAr="الموقع عربي",NameEn=" Location(Ar)"} },



             {"RequestStatusEn",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

             {"RequestStatusAr",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

            };

        }

        #endregion



        #region ApplicationPerCurrentlocation

        public static Dictionary<int, CustomExportColumDBDictionary> GetApplicationPerCurrentlocationCustomExportDBDictionary()

        {
            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>

            {

                {1,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.JobTitleCode as JobCode"}},

                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEN as JobTitleEn"}},

                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAR as JobTitleAr"}},

                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy. SectorEN as SectorEn"}},

                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAR as SectorAr"}},

                {6,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEN as LocationEn"}},

                {7,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAR as LocationAr"}},

                {8,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},

                {9,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},

                {10,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorEn",QueryName="SectorEn as CurrentEmployeeSectorEn"}},

                {11,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorAr",QueryName="SectorAr as CurrentEmployeeSectorAr"}},

                {12,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationEn",QueryName="LocationEn as CurrentEmployeeLocationEn"}},

                {13,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationAr",QueryName="LocationAr as CurrentEmployeeLocationAr"}},

                {14,new CustomExportColumDBDictionary {ColumName="JobApplicationCreatedDate",QueryName="CreatedDate as JobApplicationCreatedDate"}},

                {15,new CustomExportColumDBDictionary {ColumName="RequestStatusEn",QueryName="RequestStatus.NameEn as RequestStatusEn"}},

                {16,new CustomExportColumDBDictionary {ColumName="RequestStatusAr",QueryName="RequestStatus.NameAr as RequestStatusAr"}},

            };

            return CustomExportDBDictionary;

        }



        public static Dictionary<string, CustomExportColum> GetApplicationPerCurrentlocationCustomExportHeadersDictionary()

        {

            return new Dictionary<string, CustomExportColum> {

             {"EmployeeNameEn",new CustomExportColum{NameAr=" الموظف",NameEn="Employee(En)"} },

             {"EmployeeNameAr",new CustomExportColum{NameAr="المنصب الحالي (عربى)",NameEn="Employee(Ar)"} },

             {"CurrentEmployeeSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },

             {"CurrentEmployeeSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentEmployeeLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },

             {"CurrentEmployeeLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },

             {"JobApplicationCreatedDate",new CustomExportColum{NameAr="تاريخ التقديم",NameEn="Date of application"} },

             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },

             {"JobTitleEn",new CustomExportColum{NameAr="المنصب انجليزى",NameEn="Position Title(En)"} },

             {"JobTitleAr",new CustomExportColum{NameAr="المنصب عربي",NameEn="Position Title(Ar)"} },

             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn=" Sector / Deputyship(En)"} },

             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة عربي",NameEn=" Sector / Deputyship(Ar)"} },

             {"LocationEn",new CustomExportColum{NameAr="الموقع انجليزي",NameEn=" Location(En)"} },

             {"LocationAr",new CustomExportColum{NameAr="الموقع عربي",NameEn=" Location(Ar)"} },

             {"RequestStatusEn",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

             {"RequestStatusAr",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },



            };

        }

        #endregion


        #region TotalNumberOfApplicationPerFutureSector

        public static Dictionary<int, CustomExportColumDBDictionary> GetTotalNumOfAppPerFutureSectorCustomExportDBDictionary()

        {

            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>

            {

                {1,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.JobTitleCode as JobCode"}},

                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEN as JobTitleEn"}},

                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAR as JobTitleAr"}},

                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy. SectorEN as SectorEn"}},

                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAR as SectorAr"}},

                {6,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEN as LocationEn"}},

                {7,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAR as LocationAr"}},



                {8,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},

                {9,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},



                {10,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorEn",QueryName="SectorEn as CurrentEmployeeSectorEn"}},

                {11,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorAr",QueryName="SectorAr as CurrentEmployeeSectorAr"}},

                {12,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationEn",QueryName="LocationEn as CurrentEmployeeLocationEn"}},

                {13,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationAr",QueryName="LocationAr as CurrentEmployeeLocationAr"}},



                {14,new CustomExportColumDBDictionary {ColumName="JobApplicationCreatedDate",QueryName="CreatedDate as JobApplicationCreatedDate"}},



                {15,new CustomExportColumDBDictionary {ColumName="RequestStatusEn",QueryName="RequestStatus.NameEn as RequestStatusEn"}},

                {16,new CustomExportColumDBDictionary {ColumName="RequestStatusAr",QueryName="RequestStatus.NameAr as RequestStatusAr"}},



            };

            return CustomExportDBDictionary;

        }



        public static Dictionary<string, CustomExportColum> GetTotalNumOfAppPerFutureSectorCustomExportHeadersDictionary()

        {

            return new Dictionary<string, CustomExportColum> {

             {"EmployeeNameEn",new CustomExportColum{NameAr=" الموظف",NameEn="Employee(En)"} },

             {"EmployeeNameAr",new CustomExportColum{NameAr="المنصب الحالي (عربى)",NameEn="Employee(Ar)"} },



             {"CurrentEmployeeSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },

             {"CurrentEmployeeSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentEmployeeLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },

             {"CurrentEmployeeLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },



             {"JobApplicationCreatedDate",new CustomExportColum{NameAr="تاريخ التقديم",NameEn="Date of application"} },



             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },

             {"JobTitleEn",new CustomExportColum{NameAr="المنصب انجليزى",NameEn="Position Title(En)"} },

             {"JobTitleAr",new CustomExportColum{NameAr="المنصب عربي",NameEn="Position Title(Ar)"} },



             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn=" Sector / Deputyship(En)"} },

             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة عربي",NameEn=" Sector / Deputyship(Ar)"} },



             {"LocationEn",new CustomExportColum{NameAr="الموقع انجليزي",NameEn=" Location(En)"} },

             {"LocationAr",new CustomExportColum{NameAr="الموقع عربي",NameEn=" Location(Ar)"} },



             {"RequestStatusEn",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

             {"RequestStatusAr",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },



            };

        }

        #endregion



        #region TotalNumberOfApplicationPerFuturelocation

        public static Dictionary<int, CustomExportColumDBDictionary> GetApplicationPerFuturelocationCustomExportDBDictionary()

        {

            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>

            {

                {1,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.JobTitleCode as JobCode"}},

                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEN as JobTitleEn"}},

                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAR as JobTitleAr"}},

                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy. SectorEN as SectorEn"}},

                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAR as SectorAr"}},

                {6,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEN as LocationEn"}},

                {7,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAR as LocationAr"}},



                {8,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},

                {9,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},



                {10,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorEn",QueryName="SectorEn as CurrentEmployeeSectorEn"}},

                {11,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorAr",QueryName="SectorAr as CurrentEmployeeSectorAr"}},

                {12,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationEn",QueryName="LocationEn as CurrentEmployeeLocationEn"}},

                {13,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationAr",QueryName="LocationAr as CurrentEmployeeLocationAr"}},



                {14,new CustomExportColumDBDictionary {ColumName="JobApplicationCreatedDate",QueryName="CreatedDate as JobApplicationCreatedDate"}},



                {15,new CustomExportColumDBDictionary {ColumName="RequestStatusEn",QueryName="RequestStatus.NameEn as RequestStatusEn"}},

                {16,new CustomExportColumDBDictionary {ColumName="RequestStatusAr",QueryName="RequestStatus.NameAr as RequestStatusAr"}},



            };

            return CustomExportDBDictionary;

        }



        public static Dictionary<string, CustomExportColum> GetApplicationPerFuturelocationCustomExportHeadersDictionary()

        {

            return new Dictionary<string, CustomExportColum> {

             {"EmployeeNameEn",new CustomExportColum{NameAr=" الموظف",NameEn="Employee(En)"} },

             {"EmployeeNameAr",new CustomExportColum{NameAr="المنصب الحالي (عربى)",NameEn="Employee(Ar)"} },



             {"CurrentEmployeeSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },

             {"CurrentEmployeeSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentEmployeeLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },

             {"CurrentEmployeeLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },



             {"JobApplicationCreatedDate",new CustomExportColum{NameAr="تاريخ التقديم",NameEn="Date of application"} },



             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },

             {"JobTitleEn",new CustomExportColum{NameAr="المنصب انجليزى",NameEn="Position Title(En)"} },

             {"JobTitleAr",new CustomExportColum{NameAr="المنصب عربي",NameEn="Position Title(Ar)"} },



             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn=" Sector / Deputyship(En)"} },

             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة عربي",NameEn=" Sector / Deputyship(Ar)"} },



             {"LocationEn",new CustomExportColum{NameAr="الموقع انجليزي",NameEn=" Location(En)"} },

             {"LocationAr",new CustomExportColum{NameAr="الموقع عربي",NameEn=" Location(Ar)"} },



             {"RequestStatusEn",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

             {"RequestStatusAr",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },



            };

        }

        #endregion



        #region NumOfAppRejectedByCurrentManager

        public static Dictionary<int, CustomExportColumDBDictionary> GetNumOfAppRejectedByCurrentManagerCustomExportDBDictionary()

        {

            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>

            {

                {1,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.JobTitleCode as JobCode"}},

                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEN as JobTitleEn"}},

                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAR as JobTitleAr"}},

                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy. SectorEN as SectorEn"}},

                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAR as SectorAr"}},

                {6,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEN as LocationEn"}},

                {7,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAR as LocationAr"}},



                {8,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},

                {9,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},



                {10,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorEn",QueryName="SectorEn as CurrentEmployeeSectorEn"}},

                {11,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorAr",QueryName="SectorAr as CurrentEmployeeSectorAr"}},

                {12,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationEn",QueryName="LocationEn as CurrentEmployeeLocationEn"}},

                {13,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationAr",QueryName="LocationAr as CurrentEmployeeLocationAr"}},



                {14,new CustomExportColumDBDictionary {ColumName="JobApplicationCreatedDate",QueryName="CreatedDate as JobApplicationCreatedDate"}},



                {15,new CustomExportColumDBDictionary {ColumName="RequestStatusEn",QueryName="RequestStatus.NameEn as RequestStatusEn"}},

                {16,new CustomExportColumDBDictionary {ColumName="RequestStatusAr",QueryName="RequestStatus.NameAr as RequestStatusAr"}},



                {17,new CustomExportColumDBDictionary {ColumName="RejectedByAr",QueryName="RejectedByAr"}},

                {18,new CustomExportColumDBDictionary {ColumName="RejectedByEn",QueryName="RejectedByEn"}},





            };

            return CustomExportDBDictionary;

        }



        public static Dictionary<string, CustomExportColum> GetNumOfAppRejectedByCurrentManagerCustomExportHeadersDictionary()

        {

            return new Dictionary<string, CustomExportColum> {

             {"EmployeeNameEn",new CustomExportColum{NameAr=" الموظف",NameEn="Employee(En)"} },

             {"EmployeeNameAr",new CustomExportColum{NameAr="المنصب الحالي (عربى)",NameEn="Employee(Ar)"} },



             {"CurrentEmployeeSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },

             {"CurrentEmployeeSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentEmployeeLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },

             {"CurrentEmployeeLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },



             {"JobApplicationCreatedDate",new CustomExportColum{NameAr="تاريخ التقديم",NameEn="Date of application"} },



             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },

             {"JobTitleEn",new CustomExportColum{NameAr="المنصب انجليزى",NameEn="Position Title(En)"} },

             {"JobTitleAr",new CustomExportColum{NameAr="المنصب عربي",NameEn="Position Title(Ar)"} },



             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn=" Sector / Deputyship(En)"} },

             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة عربي",NameEn=" Sector / Deputyship(Ar)"} },



             {"LocationEn",new CustomExportColum{NameAr="الموقع انجليزي",NameEn=" Location(En)"} },

             {"LocationAr",new CustomExportColum{NameAr="الموقع عربي",NameEn=" Location(Ar)"} },



             {"RequestStatusEn",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

             {"RequestStatusAr",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },



             {"RejectedByEn",new CustomExportColum{NameAr=" مرفوض من ",NameEn=" Rejected By(En)"} },

             {"RejectedByAr",new CustomExportColum{NameAr=" مرفوض من ",NameEn=" Rejected By(Ar)"} },



            };

        }

        #endregion





        #region NumOfRejectedAppByBusiness

        public static Dictionary<int, CustomExportColumDBDictionary> GetNumOfRejectedAppByBusinessCustomExportDBDictionary()

        {

            Dictionary<int, CustomExportColumDBDictionary> CustomExportDBDictionary = new Dictionary<int, CustomExportColumDBDictionary>

            {

                {1,new CustomExportColumDBDictionary {ColumName="JobCode",QueryName="JobVacancy.JobTitleCode as JobCode"}},

                {2,new CustomExportColumDBDictionary {ColumName="JobTitleEn",QueryName="JobVacancy.JobTitleEN as JobTitleEn"}},

                {3,new CustomExportColumDBDictionary {ColumName="JobTitleAr",QueryName="JobVacancy.JobTitleAR as JobTitleAr"}},

                {4,new CustomExportColumDBDictionary {ColumName="SectorEn",QueryName="JobVacancy. SectorEN as SectorEn"}},

                {5,new CustomExportColumDBDictionary {ColumName="SectorAr",QueryName="JobVacancy.SectorAR as SectorAr"}},

                {6,new CustomExportColumDBDictionary {ColumName="LocationEn",QueryName="JobVacancy.LocationEN as LocationEn"}},

                {7,new CustomExportColumDBDictionary {ColumName="LocationAr",QueryName="JobVacancy.LocationAR as LocationAr"}},



                {8,new CustomExportColumDBDictionary {ColumName="EmployeeNameEn",QueryName="EmployeeNameEn"}},

                {9,new CustomExportColumDBDictionary {ColumName="EmployeeNameAr",QueryName="EmployeeNameAr"}},



                {10,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorEn",QueryName="SectorEn as CurrentEmployeeSectorEn"}},

                {11,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeSectorAr",QueryName="SectorAr as CurrentEmployeeSectorAr"}},

                {12,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationEn",QueryName="LocationEn as CurrentEmployeeLocationEn"}},

                {13,new CustomExportColumDBDictionary {ColumName="CurrentEmployeeLocationAr",QueryName="LocationAr as CurrentEmployeeLocationAr"}},



                {14,new CustomExportColumDBDictionary {ColumName="JobApplicationCreatedDate",QueryName="CreatedDate as JobApplicationCreatedDate"}},



                {15,new CustomExportColumDBDictionary {ColumName="RequestStatusEn",QueryName="RequestStatus.NameEn as RequestStatusEn"}},

                {16,new CustomExportColumDBDictionary {ColumName="RequestStatusAr",QueryName="RequestStatus.NameAr as RequestStatusAr"}},



                {17,new CustomExportColumDBDictionary {ColumName="RejectedByAr",QueryName="RejectedByAr"}},

                {18,new CustomExportColumDBDictionary {ColumName="RejectedByEn",QueryName="RejectedByEn"}},





            };

            return CustomExportDBDictionary;

        }



        public static Dictionary<string, CustomExportColum> GetNumOfRejectedAppByBusinessCustomExportHeadersDictionary()

        {

            return new Dictionary<string, CustomExportColum> {

             {"EmployeeNameEn",new CustomExportColum{NameAr=" الموظف",NameEn="Employee(En)"} },

             {"EmployeeNameAr",new CustomExportColum{NameAr="المنصب الحالي (عربى)",NameEn="Employee(Ar)"} },

             {"CurrentEmployeeSectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn="Current Sector / Deputyship(En)"} },

             {"CurrentEmployeeSectorAr",new CustomExportColum{NameAr="القطاع / الوكالة الحالية عربي",NameEn="Current Sector / Deputyship(Ar)"} },

             {"CurrentEmployeeLocationEn",new CustomExportColum{NameAr="الموقع الحالي انجليزي",NameEn="Current Location(En)"} },

             {"CurrentEmployeeLocationAr",new CustomExportColum{NameAr="الموقع الحالي عربي",NameEn="Current Location(Ar)"} },


             {"JobApplicationCreatedDate",new CustomExportColum{NameAr="تاريخ التقديم",NameEn="Date of application"} },

             {"JobCode",new CustomExportColum{NameAr="كود الوظيفة ",NameEn="Job Cod"} },

             {"JobTitleEn",new CustomExportColum{NameAr="المنصب انجليزى",NameEn="Position Title(En)"} },

             {"JobTitleAr",new CustomExportColum{NameAr="المنصب عربي",NameEn="Position Title(Ar)"} },



             {"SectorEn",new CustomExportColum{NameAr="القطاع / الوكالة انجليزى",NameEn=" Sector / Deputyship(En)"} },

             {"SectorAr",new CustomExportColum{NameAr="القطاع / الوكالة عربي",NameEn=" Sector / Deputyship(Ar)"} },



             {"LocationEn",new CustomExportColum{NameAr="الموقع انجليزي",NameEn=" Location(En)"} },

             {"LocationAr",new CustomExportColum{NameAr="الموقع عربي",NameEn=" Location(Ar)"} },



             {"RequestStatusEn",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },

             {"RequestStatusAr",new CustomExportColum{NameAr="حالةالطلب",NameEn="Request Status"} },



             {"RejectedByEn",new CustomExportColum{NameAr=" مرفوض من ",NameEn=" Rejected By(En)"} },

             {"RejectedByAr",new CustomExportColum{NameAr=" مرفوض من ",NameEn=" Rejected By(Ar)"} },



            };

        }

        #endregion



    }

}
