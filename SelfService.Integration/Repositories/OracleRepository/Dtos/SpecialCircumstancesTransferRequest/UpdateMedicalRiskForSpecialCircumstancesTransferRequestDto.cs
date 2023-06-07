namespace SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest
{
    public class UpdateMedicalRiskForSpecialCircumstancesTransferRequestDto
    {
        public string RequstOrder { get; set; }
        public string MedicalRiskStatusCode { get; set; }
        public string MedicalRiskStatusName { get; set; }
    }
}
