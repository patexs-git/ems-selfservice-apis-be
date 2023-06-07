using System;
using System.Collections.Generic;

namespace SelfService.Domain.Lookup
{
    public class ConsoleService
    {
        public static readonly ConsoleService UpdateInformation = new ConsoleService(UpdateInformationId, "Update Information", "تحديث البيانات", ConsoleRequest.GetByConsoleServiceId(UpdateInformationId), new List<ConsoleGroup>());
        public static readonly ConsoleService Declarations = new ConsoleService(DeclarationsId, "Declarations", "الإقرارات", ConsoleRequest.GetByConsoleServiceId(DeclarationsId), new List<ConsoleGroup>() { ConsoleGroup.CPUOfficers });
        public static readonly ConsoleService Collection = new ConsoleService(CollectionId, "Collection", "التحصيل", ConsoleRequest.GetByConsoleServiceId(CollectionId), new List<ConsoleGroup>() { ConsoleGroup.CollectionOfficers });
        public static readonly ConsoleService Registration = new ConsoleService(RegistrationId, "Registration", "التسجيل", ConsoleRequest.GetByConsoleServiceId(RegistrationId), new List<ConsoleGroup>() { ConsoleGroup.RegistrationOfficers, ConsoleGroup.CPUOfficers });
        public static readonly ConsoleService Entries = new ConsoleService(EntriesId, "Entries", "القيود", ConsoleRequest.GetByConsoleServiceId(EntriesId), new List<ConsoleGroup>() { ConsoleGroup.EntriesOfficers });
        public static readonly ConsoleService Installment = new ConsoleService(InstallmentId, "Installment", "التقسيط", ConsoleRequest.GetByConsoleServiceId(InstallmentId), new List<ConsoleGroup>() { ConsoleGroup.EntriesOfficers });
        public static readonly ConsoleService CertificateIssuing = new ConsoleService(CertificateIssuingId, "Certificate Issuing", "اصدار شهادة", ConsoleRequest.GetByConsoleServiceId(CertificateIssuingId), new List<ConsoleGroup>());
        public static readonly ConsoleService TranslationService = new ConsoleService(CertificateIssuingId, "Translation Request", "طلب ترجمه", ConsoleRequest.GetByConsoleServiceId(TranslationServiceId), new List<ConsoleGroup>());

        private ConsoleService(Guid id, string nameEn, string nameAr, List<ConsoleRequest> consoleRequests, List<ConsoleGroup> consoleGroups)
        {
            Id = id;
            NameEn = nameEn;
            NameAr = nameAr;
            ConsoleRequests = consoleRequests;
            ConsoleGroups = consoleGroups;
        }

        public static IEnumerable<ConsoleService> GetAll =>
            new[]
            {
                Declarations,Collection,Registration,Entries,Installment
            };

        public Guid Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public List<ConsoleRequest> ConsoleRequests { get; set; } = new List<ConsoleRequest>();
        public List<ConsoleGroup> ConsoleGroups { get; set; } = new List<ConsoleGroup>();

        #region ConsoleRequestIds
        public static Guid UpdateInformationId => new Guid("EA6304C2-D85B-4FF0-98FE-A8B98A95E5F3");
        public static Guid DeclarationsId => new Guid("EA6304C2-D85B-4FF0-98FE-A7B98A95E5F3");
        public static Guid CollectionId => new Guid("EA6343C2-D85B-4FF0-98FE-A7B98A95E5F3");
        public static Guid RegistrationId => new Guid("EA6343C2-D85B-4FF0-98FE-A7A89B99E5F3");
        public static Guid EntriesId => new Guid("EA6343C2-D85B-4FF0-98FE-A7A89B88E5F3");
        public static Guid InstallmentId => new Guid("85DCA562-98A8-405B-87CA-C68500DC6FC1");
        public static Guid CertificateIssuingId => new Guid("EA6343C2-D85B-4FF0-98FE-A7A89B95E5F3");
        public static Guid TranslationServiceId => new Guid("BD94304B-F014-4A4C-A569-835CE68D603D");
        #endregion
    }
}
