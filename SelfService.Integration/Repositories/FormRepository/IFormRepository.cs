using System.Threading.Tasks;
using SelfService.Integration.Repositories.FormRepository.Dtos.FormView;

namespace SelfService.Integration.Repositories.FormRepository
{
    public interface IFormRepository
    {
        Task<object> GetForm(string formCode, int? version = null);
        Task<object> GetEditForm(ViewFormRequest request);
        Task<object> GetViewForm(ViewFormRequest request);
    }
}
