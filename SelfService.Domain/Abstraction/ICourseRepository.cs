using Youxel.EntityFramework;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SelfService.Domain.Abstraction
{
    public interface ICourseRepository : IRepository<TR_Course>
    {
        Task<List<TR_Course>> GetCourseList();
        Task<Guid> AddNewCourse(TR_Course newCourse);
        Task<TR_Course> GetCourseById(string courseGuid);
    }
}
