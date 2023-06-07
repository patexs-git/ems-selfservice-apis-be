using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Dtos.RequestAndResponse;

namespace SelfService.Domain.DTO.Leaves
{
    public class ContinueEducationCheckResponseDto : GlobalResponse
    {
        public new ContinueEducationCheckResponseResultDto Result { get; set; }
    }

    public class ContinueEducationCheckResponseResultDto
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }
    }
}
