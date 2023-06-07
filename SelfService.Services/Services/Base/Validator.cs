using System;
using System.Threading.Tasks;

namespace SelfService.Services.Services.Base
{
    public class Validator<T> :  IValidator<T> where T : class
    {
        public virtual async Task<(bool, string)> Validate(T entity)
        {
            throw new NotImplementedException();
        }
    }
}
