using System;
using System.Data;
using System.Data.Entity;

namespace EM.Entities
{
    class OracleTransaction : IDbTransaction
    {
        private readonly IOracleContext _dbContext;
        private readonly DbContextTransaction _transaction;

        public OracleTransaction(IOracleContext dbContext, IsolationLevel isolationLevel)
        {
            _dbContext = dbContext;
            _transaction = dbContext.Database.BeginTransaction();
            this.IsolationLevel = isolationLevel;
        }

        public IDbConnection Connection => _dbContext.Database.Connection;

        public IsolationLevel IsolationLevel { get; }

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
