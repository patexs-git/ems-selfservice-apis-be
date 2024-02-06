using System.Threading.Tasks;
using SelfService.Entities.Entities;
using SelfService.Services.Services.RequestCommentsService.Dto;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.RequestCommentsService
{
    public interface IRequestCommentService : ICrudService<RequestComment, AddRequestCommentDto, RequestCommentDto>
    {
        Task<ServiceOutput> GetByRequestIdAsync(string requestId, string userName,bool isAdmin);
        Task<ServiceOutput> AddBpmCommentAsync(AddBpmRequestCommentDto model);

        Task<ServiceOutput> AddCommentAsync(AddRequestCommentDto model, string userEmail, bool isAdmin);
        Task<ServiceOutput> UpdateCommentAsync(AddRequestCommentDto model, string userEmail, bool isAdmin);
    }
}
