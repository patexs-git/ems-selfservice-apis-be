using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System.Threading.Tasks;
using System;
using ServiceStack.Redis.Support.Queue.Implementation;
using System.Linq;
using System.Collections.Generic;

namespace SelfService.DAL.Repository
{
    public class CourseRepository : Repository<TR_Course>, ICourseRepository
    {
        private DbContext _context;
        public CourseRepository(DbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<TR_Course>> GetCourseList()
        {
            var dateAfter45Day = DateTime.Now.AddDays(45);
            var entity = (await FindAllAsync(x => !x.isCustomCourse && x.StartDate.Date >= dateAfter45Day.Date)).ToList();
            if (entity != null || entity.Count != 0)
                return entity;
            return null;
        }

        public async Task<Guid> AddNewCourse(TR_Course newCourse)
        {
            var result = await AddAsync(newCourse);
            await _context.SaveChangesAsync();
            return result.Id;
        }

        public async Task<TR_Course> GetCourseById(string courseGuid)
        {
            var entity = (await GetAsync(x => x.Id==new Guid(courseGuid)));
            if (entity != null)
                return entity;
            return null;
        }
    }
}
