using System;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    public class UpdateCompensationDirectorSendBackDto
    {
        public Guid Id { get; set; }
        public bool IsSendBack { get; set; }
        public string SendBackReason { get; set; }
    }
}
