using System.Threading.Tasks;

namespace SelfService.Services.Services.Base
{
    public interface IValidator<in T> where T : class
    {
        Task<(bool, string)> Validate(T entity);
    }
}
