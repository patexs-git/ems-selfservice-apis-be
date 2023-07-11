using Youxel.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using SelfService.DAL.DataContext;
using Microsoft.Extensions.Configuration;
using System.Linq;
using System;
using SelfService.Entities.Enum;
using OfficeOpenXml.FormulaParsing.ExpressionGraph;

namespace SelfService.DAL.Repository
{
    public class SavingDeductionRepository : Repository<SavingDeduction>, ISavingDeductionRepository
    {

        private readonly SelfServiceDbContext context;

        public SavingDeductionRepository(SelfServiceDbContext context, IConfiguration configuration, DbContext dbContext) :
           base(dbContext)
        {
            this.context = context;
        }

        public async Task<List<SavingDeduction>> GetListOfStaleTempStop()
        {

            var records = await context.SavingDeductions.AsNoTracking()
           .Where(d =>
                   d.MasterRequestStatus == MasterRequestStatus.TemporaryStop
                   && DateTime.Today > d.TemporaryStopdeductionEndDate
                ).Include(x => x.SavingDeductionActions)
           .AsNoTracking()
           .ToListAsync();

            return records;
        }

        public async Task<List<SavingDeduction>> GetPendingTemporaryStopsAsync()
        {
            return await FilterPengingRequestsAsync(SavingDeductionRequestType.TemporaryStop, MasterRequestStatus.Active);
        }

        public async Task<List<SavingDeduction>> GetPendingWithdrawsAsync()
        {
            return await FilterPengingRequestsAsync(SavingDeductionRequestType.Withdraw, MasterRequestStatus.TemporaryStop, MasterRequestStatus.Active);
        }

        public async Task<List<SavingDeduction>> GetPendingUpdateRatioAsync()
        {
            return await FilterPengingRequestsAsync(SavingDeductionRequestType.UpdateTheRationPercentage, MasterRequestStatus.Active);
        }

        public void UpdateSavingDeduction(SavingDeduction entity)
        {
            //to avoid same entity tracking
            context.Update(entity);
            context.SaveChanges();
        }


        public async Task<List<SavingDeduction>> GetPendingContinueProgramAsync()
        {
            return await FilterPengingRequestsAsync(SavingDeductionRequestType.ContinueTheProgram, MasterRequestStatus.TemporaryStop);
        }

        private async Task<List<SavingDeduction>> FilterPengingRequestsAsync(SavingDeductionRequestType requestType, params MasterRequestStatus?[] statuses)
        {
            var savingDeductions = await context.SavingDeductions
             .AsNoTracking()
             .Where(x => statuses.Contains(x.MasterRequestStatus))
             .Include(x => x.SavingDeductionActions
                     )
             .Where(x => x.SavingDeductionActions.Any())
             .ToListAsync();

            Func<SavingDeductionAction, bool> filter = x => true;
            if (requestType == SavingDeductionRequestType.UpdateTheRationPercentage)
                filter = x => x.RequestType == requestType;
            savingDeductions.ForEach(x =>
            {
                x.SavingDeductionActions = x.SavingDeductionActions.Where(x => x.RequestStatus == SavingDeductionActionStatus.Approved).Where(filter)
                                                        .OrderByDescending(x => x.CompletionDate)
                                                        .ToList();
            });



            var result = savingDeductions
                    .Where(x => x.SavingDeductionActions.Any()
                    && x.SavingDeductionActions.First().RequestType == requestType);

            if (result != null)
                if (requestType == SavingDeductionRequestType.TemporaryStop)
                {
                    result = result.Where(x => x.SavingDeductionActions.First().TemporaryStopDate <= DateTime.Today);
                }
                else if (requestType == SavingDeductionRequestType.Withdraw)
                {
                    result = result.Where(x => x.SavingDeductionActions.First().WithdrawDeductionEndDate <= DateTime.Today);
                }
                else if (requestType == SavingDeductionRequestType.UpdateTheRationPercentage)
                {
                    result = result.Where(x => x.SavingDeductionActions.First().EffectiveDate <= DateTime.Today && x.LastRatioPercentage != x.SavingDeductionActions.First().RatioPercentage);
                }
                else if (requestType == SavingDeductionRequestType.ContinueTheProgram)
                {
                    result = result.Where(x => x.SavingDeductionActions.First().EffectiveDate <= DateTime.Today);
                }

            return result.ToList();
        }


    }
}