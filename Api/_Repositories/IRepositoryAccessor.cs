using Api.Configurations;
using Api.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace Api._Repositories
{
     [DependencyInjectionAttribute(ServiceLifetime.Scoped)]
    public interface IRepositoryAccessor
    {
        IRepository<STAnnualExports> STAnnualExports { get; }
        IRepository<STBasicStockDUGI_Lists> STBasicStockDUGI_Lists { get; }
        IRepository<STBasicStockDUs> STBasicStockDUs { get; }
        IRepository<STBasicStocks> STBasicStocks { get; }
        IRepository<STBreakdownLists> STBreakdownLists { get; }
        IRepository<STBreakdownSheetFileNames> STBreakdownSheetFileNames { get; }

        Task SaveChangesAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}