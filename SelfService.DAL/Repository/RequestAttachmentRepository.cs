using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;

namespace SelfService.DAL.Repository
{
    public class RequestAttachmentRepository : Repository<RequestAttachment> , IRequestAttachmentRepository
    {
        private DbContext _context;
        public RequestAttachmentRepository(DbContext context) : base(context)
        {
            _context = context;
        }
    }
}
