using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace Api._Repositories
{
    public class RepositoryAccessor: IRepositoryAccessor
    {
        private readonly DBContext _context;

        public RepositoryAccessor(DBContext context)
        {
            _context = context;

        }

        public IRepository<STAnnualExports> STAnnualExports => new Repository<STAnnualExports>(_context);
        public IRepository<STBasicStockDUGI_Lists> STBasicStockDUGI_Lists => new Repository<STBasicStockDUGI_Lists>(_context);
        public IRepository<STBasicStockDUs> STBasicStockDUs => new Repository<STBasicStockDUs>(_context);
        public IRepository<STBasicStocks> STBasicStocks => new Repository<STBasicStocks>(_context);
        public IRepository<STBreakdownLists> STBreakdownLists => new Repository<STBreakdownLists>(_context);
        public IRepository<STBreakdownSheetFileNames> STBreakdownSheetFileNames => new Repository<STBreakdownSheetFileNames>(_context);

       public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        Task IRepositoryAccessor.SaveChangesAsync()
        {
            return SaveChangesAsync();
        }
    }
}