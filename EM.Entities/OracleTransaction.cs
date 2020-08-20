using System;
using System.Data;
using System.Data.Entity;

namespace EM.Entities
{
    class OracleTransaction : IDbTransaction
    {
        private readonly IOracleContext _dbContext;
        private readonly DbContextTransaction _transaction;
        private readonly Func<IsolationLevel> _getIsolationLevel;

        public OracleTransaction(IOracleContext dbContext, Func<IsolationLevel> getIsolationLevel)
        {
            _dbContext = dbContext;
            _transaction = dbContext.Database.BeginTransaction();
            _getIsolationLevel = getIsolationLevel;
        }

        public IDbConnection Connection => _dbContext.Database.Connection;

        public IsolationLevel IsolationLevel => _getIsolationLevel();

        public void Commit()
        {
            _transaction.Commit();
        }

        public void Dispose()
        {
            _transaction.Dispose();
        }

        public void Rollback()
        {
            _transaction.Rollback();
        }
    }
}
