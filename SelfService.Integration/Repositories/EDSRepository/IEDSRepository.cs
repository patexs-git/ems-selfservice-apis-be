using SelfService.Domain.DTO.LOV;
using SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SelfService.Integration.Repositories.EDSRepository
{
    public interface IEDSRepository
    {
        Task<List<ValueDto>> GetValuesByListCodeAsync(string code, string Language);
    }
}
