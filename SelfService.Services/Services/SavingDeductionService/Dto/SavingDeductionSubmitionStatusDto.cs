using SelfService.Entities.Enum;

namespace SelfService.Services.Services.SavingDeductionService.Dto
{
    public class SavingDeductionSubmitionStatusDto
    {
        public int SubmitStatus { get; set; }//SavingSubmitStatus
        public int TempStopSubmitStatus { get; set; }//UpdateRatioTempStopSubmitStatus
        public int UpdateRatioSubmitStatus { get; set; }//UpdateRatioTempStopSubmitStatus

    }
}
