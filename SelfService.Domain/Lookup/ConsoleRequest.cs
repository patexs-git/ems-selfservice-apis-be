using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;

namespace SelfService.Domain.Lookup
{
    public class ConsoleRequest
    {
        #region UpdateInformation
        public static readonly ConsoleRequest IssuingCertificate = new ConsoleRequest("IssuingCertificate", "Issuing a certificate", "اصدار شهادة", ConsoleService.UpdateInformationId);
        public static readonly ConsoleRequest UpdateRegistrationInformation = new ConsoleRequest("UpdateRegistrationInformation", "Update registration information", "تحديث بيانات التسجيل", ConsoleService.UpdateInformationId);
        public static readonly ConsoleRequest CapitalAmendment = new ConsoleRequest("CapitalAmendment", "Capital amendment", "تعديل رأس المال", ConsoleService.UpdateInformationId);
        public static readonly ConsoleRequest ModifyTheStartingOfProportionsPartners = new ConsoleRequest("ModifyTheStartingOfProportionsPartners", "Modify the starting of proportions Partners", "تعديل نسب الشركاء", ConsoleService.UpdateInformationId);
        public static readonly ConsoleRequest EffectiveDateModification = new ConsoleRequest("EffectiveDateModification", "Effective date modification", "تعديل تاريخ النفاذ", ConsoleService.UpdateInformationId);
        #endregion

        #region Declarations
        public static readonly ConsoleRequest TransferfqtminVAT = new ConsoleRequest("TransferfqtminVAT", "Transfer from quarter to monthly in VAT", "التحويل من ربعي إلى شهري في ضريبة القيمة المضافة", ConsoleService.DeclarationsId);
        public static readonly ConsoleRequest TransferfetAccounts = new ConsoleRequest("TransferfetAccounts", "Transfer from estimated to accounts", "التحويل من تقديري إلى حسابات", ConsoleService.DeclarationsId);
        public static readonly ConsoleRequest DeclarationIssuingAmendment = new ConsoleRequest("DeclarationIssuingAmendment", "Declaration Issuing/Amendment", "إصدار أو تعديل إقرار", ConsoleService.DeclarationsId);
        public static readonly ConsoleRequest DeleteAdeclaration = new ConsoleRequest("DeleteAdeclaration", "Delete a declaration", "حذف إقرار", ConsoleService.DeclarationsId);

        #endregion

        #region Collection
        public static readonly ConsoleRequest Closecollection = new ConsoleRequest("closecollection", "Close a collection case request", "طلب إقفال حالة تحصيل", ConsoleService.CollectionId);
        public static readonly ConsoleRequest CancellationInstallmentPlan = new ConsoleRequest("CancellationInstallmentPlan", "Cancellation of the installment plan due to the presence of an examination status for the declaration", "إلغاء خطة التقسيط لوجود حالة فحص للإقرار", ConsoleService.CollectionId);
        #endregion

        #region Registration
        public static readonly ConsoleRequest ExciseRPDT = new ConsoleRequest("ExciseRPDT", "Excise registration PDT", "تسجيل في الضريبة الانتقائية", ConsoleService.RegistrationId);
        public static readonly ConsoleRequest TINVAT = new ConsoleRequest("TINVAT", "TIN & VAT registration PDT", "تسجيل رقم مميز وضريبة القيمة المضافة", ConsoleService.RegistrationId);
        public static readonly ConsoleRequest ReactivateVAT = new ConsoleRequest("ReactivateVAT", "Reactivate VAT Registration PDT", "إعادة تفعيل ضريبة القيمة المضافة", ConsoleService.RegistrationId);
        public static readonly ConsoleRequest ReactivateExcise = new ConsoleRequest("ReactivateExcise", "Reactive Excise Registration PDT", "إعادة تفعيل التسجيل في الضريبة الانتقائية", ConsoleService.RegistrationId);
        public static readonly ConsoleRequest ReactivateTIN = new ConsoleRequest("ReactivateTIN", "Reactivate TIN Registration PDT", "إعادة تفعيل رقم مميز", ConsoleService.RegistrationId);
        public static readonly ConsoleRequest VATRegistration = new ConsoleRequest("VATRegistration", "VAT Registration PDT", "تسجيل ضريبة القيمة المضافة", ConsoleService.RegistrationId);
        public static readonly ConsoleRequest TINRegistration = new ConsoleRequest("TINRegistration", "TIN Registration PDT", "تسجيل رقم مميز", ConsoleService.RegistrationId);
        #endregion

        #region Entries
        public static readonly ConsoleRequest MaintenanceTaxpayersAccounts = new ConsoleRequest("MaintenanceTaxpayersAccounts", "Maintenance taxpayers accounts", "صيانة حسابات المكلفين", ConsoleService.EntriesId);
        public static readonly ConsoleRequest EntriesInsertionAndCancelation = new ConsoleRequest("EntriesInsertionAndCancelation", "Entries insertion and cancelation", "إدراج وإلغاء القيود", ConsoleService.EntriesId);
        #endregion

        #region Installment
        public static readonly ConsoleRequest ApprovedInstallmentPlanInsertion = new ConsoleRequest("ApprovedInstallmentPlanInsertion", "Approved installment plan insertion", "إدراج خطة تقسيط معتمدة", ConsoleService.InstallmentId);
        #endregion
        #region CertificateIssuing
        public static readonly ConsoleRequest CertificateIssuing = new ConsoleRequest("CertificateIssuing", "Certificate Issuing", "اصدار شهادة", ConsoleService.CertificateIssuingId);
        #endregion
        #region TranslationService
        public static readonly ConsoleRequest TranslationService = new ConsoleRequest("TRS", "Translation Request", "طلب ترجمة", ConsoleService.TranslationServiceId);
        #endregion
        private ConsoleRequest(string code, string nameEn, string nameAr, Guid consoleServiceId)
        {
            Code = code;
            NameEn = nameEn;
            NameAr = nameAr;
            ConsoleServiceId = consoleServiceId;
        }

        public static IEnumerable<ConsoleRequest> GetAll =>
          new[]
          {
                IssuingCertificate,UpdateRegistrationInformation,CapitalAmendment,ModifyTheStartingOfProportionsPartners,EffectiveDateModification,
                TransferfqtminVAT,TransferfetAccounts,DeclarationIssuingAmendment,DeleteAdeclaration,
                Closecollection,CancellationInstallmentPlan,
                ExciseRPDT,TINVAT,ReactivateVAT,ReactivateExcise,ReactivateTIN,VATRegistration,TINRegistration,
                MaintenanceTaxpayersAccounts,EntriesInsertionAndCancelation,
                ApprovedInstallmentPlanInsertion,CertificateIssuing,TranslationService
          };

        public static List<ConsoleRequest> GetByConsoleServiceId(Guid id) => GetAll.Where(c => c.ConsoleServiceId == id).ToList();

        public string Code { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public Guid ConsoleServiceId { get; set; }
    }
}
