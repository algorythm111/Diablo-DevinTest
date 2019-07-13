using System.Data.Entity;

namespace EM.Entities
{
    public class OracleDbContextTransaction : IOracleDbContextTransaction
    {

        private readonly DbContextTransaction _dbContextTransaction;

        public OracleDbContextTransaction(DbContextTransaction dbContextTransaction)
        {
            _dbContextTransaction = dbContextTransaction;
        }

        public void Dispose()
        {
            _dbContextTransaction.Dispose();
        }

        public void Commit()
        {
            _dbContextTransaction.Commit();
        }

        public void Rollback()
        {
            _dbContextTransaction.Rollback();
        }

        public bool IsWithinTransaction()
        {
            return _dbContextTransaction != null;
        }
    }
}