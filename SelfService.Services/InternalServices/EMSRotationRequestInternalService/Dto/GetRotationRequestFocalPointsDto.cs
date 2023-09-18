using System.Collections.Generic;

namespace SelfService.Services.InternalServices.EMSRotationRequestInternalService.Dto
{
    public class GetRotationRequestFocalPointsDto
    {
        public List<string> HRBPFocalPoints { get; set; }
        public List<string> CompensationFocalPoints { get; set; }
    }
}
