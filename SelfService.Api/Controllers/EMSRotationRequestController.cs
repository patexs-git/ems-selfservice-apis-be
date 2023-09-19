using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SelfService.Services.Services.EMSRotationRequestService;
using Youxel;

namespace SelfService.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]

    public class EMSRotationRequestController : IJusoorController
    {
        private readonly IEMSRotationRequestService _emsRotationRequestService;
        private readonly ILogger<EMSRotationRequestController> _logger;
        public EMSRotationRequestController(IEMSRotationRequestService emsRotationRequestService, ILogger<EMSRotationRequestController> logger)
        {
            emsRotationRequestService = _emsRotationRequestService;
            _logger = logger;
        }
    }
}
