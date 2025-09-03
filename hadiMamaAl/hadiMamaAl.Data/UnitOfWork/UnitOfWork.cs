using hadiMamaAl.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly hadiMamaAlDbContext _db;
        private IDbContextTransaction _tra;

        public UnitOfWork(hadiMamaAlDbContext db)
        {
            _db = db; 
        }
        public async Task BeginTransaction()
        {
            _tra =await _db.Database.BeginTransactionAsync();   
        }

        public async Task CommitTransaction()
        {
            await _tra.CommitAsync(); 
        }

        public void Dispose()
        {
                _db.Dispose();  
        }

        public async Task RollBackTransaction()
        {
            await _tra.RollbackAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }
    }
}
