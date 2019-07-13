using System;

namespace EM.Entities
{
    public interface IOracleDbContextTransaction : IDisposable
    {
        void Commit();
        void Rollback();
        bool IsWithinTransaction();
    }
}