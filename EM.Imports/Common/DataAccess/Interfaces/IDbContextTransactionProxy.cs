using System;

namespace EM.Imports.Common.DataAccess.Interfaces
{
    public interface IDbContextTransactionProxy : IDisposable
    {
        void Commit();
        void Rollback();
    }
}
