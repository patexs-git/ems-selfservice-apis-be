using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SelfService.DAL.DataContext;
using SelfService.DAL.DataInitializer;

namespace SelfService.Test.Mock
{
    public class SelfServiceContextInMemory : SelfServiceDbContext
    {
        private static string dbId = Guid.NewGuid().ToString();
        public static SelfServiceContextInMemory GetDbContext(IDataInitializer dataInitializer)
        {
            DbContextOptions<SelfServiceDbContext> option = new DbContextOptionsBuilder<SelfServiceDbContext>()
                .UseInMemoryDatabase(dbId)
                .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .EnableSensitiveDataLogging()
                .Options;

            SelfServiceContextInMemory context = new SelfServiceContextInMemory(option, dataInitializer);
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
            return context;
        }

        private SelfServiceContextInMemory(DbContextOptions<SelfServiceDbContext> options, IDataInitializer dataInitializer)
            : base(options, dataInitializer)
        {
        }

        public static DbContextOptions SetOption(
            DbContextOptionsBuilder opt)
        {
            return opt.UseInMemoryDatabase(dbId).ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .EnableSensitiveDataLogging()
                .Options;
        }
    }
}