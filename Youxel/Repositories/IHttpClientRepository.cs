using System.Threading.Tasks;

namespace Youxel.Repositories
{
    public interface IHttpClientRepository
    {
        Task<TDO> GetPersonBriefDetails<TDO>(string personId, string businessGroupId, string email, string language, string key);
        Task<TRS> UpdateAssetAssignment<TRS,TRQ>(TRQ assignAssetRequestDto);

    }
}
