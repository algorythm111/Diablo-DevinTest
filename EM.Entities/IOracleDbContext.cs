using System;
using System.Data.Common;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;

namespace EM.Entities
{
    public interface IOracleDbContext
    {

        DbRawSqlQuery<TElement> SqlQuery<TElement>(string sql, params object[] parameters);

        int ExecuteSqlCommand(string sql, params object[] parameters);
        int ExecuteSqlCommandSkipAuditHistory(string sql, params object[] parameters);
        int ExecuteSqlCommand(TransactionalBehavior transactionalBehavior, string sql, params object[] parameters);
        //This is our Interface. We can mock BeginTransaction.
        IOracleDbContextTransaction BeginTransaction();

        Action<string> Log { get; set; }

        void SetSession(int sessionId, int companyId, int userId, int roleId, string ipAddress);

        void Initialize(bool force);

        DbConnection Connection { get; }

        IOracleDbContextTransaction CurrentTransaction { get; }

        void Truncate(string tableName);
    }
}