using EM.Entities;
using EM.Imports.Common.DataAccess.Interfaces;
using System.Data.Entity;

namespace EM.Imports.Common.DataAccess
{
    public class DbContextTransactionProxy : IDbContextTransactionProxy
    {
        private readonly DbContextTransaction _transaction;

        public DbContextTransactionProxy(IOracleContext context)
        {
            _transaction = context.Database.BeginTransaction();
        }

        public void Commit()
        {
            _transaction.Commit();
        }

        public void Rollback()
        {
            _transaction.Rollback();
        }

        public void Dispose()
        {
            _transaction.Dispose();
        }
    }
}
