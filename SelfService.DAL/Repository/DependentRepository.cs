using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class DependentRepository : Repository<Dependent>, IDependentRepository
    {
        private DbContext _context;
        public DependentRepository(DbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Dependent>> GetDependentList(List<string> relatedPersonIdExternalList)
        {
            var entity = (await FindAllAsync(x => relatedPersonIdExternalList.Contains(x.RelatedPersonIdExternal))).ToList();
            if (entity != null || entity.Count != 0)
                return entity;
            return null;
        }

        public async Task<Guid> AddNewDependent(Dependent newDependent)
        {
            var result = await AddAsync(newDependent);
            await _context.SaveChangesAsync();
            return result.Id;
        }

        public async Task<bool> UpdateDependent(Dependent dependent)
        {
            var entity = (await GetAsync(x => x.RelatedPersonIdExternal == dependent.RelatedPersonIdExternal));

            if (entity == null)
                await AddAsync(dependent);
            else
            {
                entity.needMedicalInsurance = dependent.needMedicalInsurance;
                entity.activationDate = dependent.activationDate;
                entity.FamilyCardAttachment = dependent.FamilyCardAttachment;
                entity.NationalIdAttachment = dependent.NationalIdAttachment;
                entity.ParentsFamilyCardAttachment = dependent.ParentsFamilyCardAttachment;
                _context.Update(entity);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDependent(Dependent dependent)
        {
            var entity = (await GetAsync(x => x.RelatedPersonIdExternal == dependent.RelatedPersonIdExternal));
            if (entity == null)
                return false;
            Delete(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
