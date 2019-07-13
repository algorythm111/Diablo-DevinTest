using System;
using System.Data.Common;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using Oracle.ManagedDataAccess.Client;

namespace EM.Entities
{
    public class OracleDbContext : IOracleDbContext
    {
        private readonly Database _database;

        private int _sessionId;
        private int _companyId;
        private int _userId;
        private int _roleId;
        private string _ipAddress;

        public OracleDbContext(Database database)
        {
            _database = database;
        }

        /// <summary>
        /// begin transaction
        /// </summary>
        /// <returns></returns>
        public IOracleDbContextTransaction BeginTransaction()
        {
            return new OracleDbContextTransaction(_database.BeginTransaction());
        }

        /// <summary>
        /// Log SQL statments
        /// </summary>
        public Action<string> Log
        {
            get { return _database.Log;}
            set { _database.Log = value; }
        }

        /// <summary>
        /// Set session id
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="ipAddress"></param>
        public void SetSession(int sessionId, int companyId, int userId, int roleId, string ipAddress)
        {
            _sessionId = sessionId;
            _companyId = companyId;
            _userId = userId;
            _roleId = roleId;
            _ipAddress = ipAddress;
        }

        /// <summary>
        /// Initialize database
        /// </summary>
        /// <param name="force"></param>
        public void Initialize(bool force)
        {
            _database.Initialize(force);
        }

        /// <summary>
        /// DB Connection
        /// </summary>
        public DbConnection Connection => _database.Connection;

        /// <summary>
        /// Current Transaction
        /// </summary>
        public IOracleDbContextTransaction CurrentTransaction => new OracleDbContextTransaction(_database.CurrentTransaction);

        /// <summary>
        /// Truncate Table
        /// </summary>
        /// <param name="tableName"></param>
        public void Truncate(string tableName)
        {
            ExecuteSqlCommand($"TRUNCATE TABLE {tableName}");
        }

        /// <summary>
        /// SQL Query
        /// </summary>
        /// <typeparam name="TElement"></typeparam>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public DbRawSqlQuery<TElement> SqlQuery<TElement>(string sql, params object[] parameters)
        {
            return _database.SqlQuery<TElement>(sql, parameters);
        }

        public int ExecuteSqlCommand(string sql, params object[] parameters)
        {

            if (!IsSysContext()) return _database.ExecuteSqlCommand(sql, parameters);

            int count;
            if (CurrentTransaction.IsWithinTransaction())
            {
                var p1 = new OracleParameter("p_syscontext_sessionid", _sessionId);
                var p2 = new OracleParameter("p_syscontext_companyid", _companyId);
                var p3 = new OracleParameter("p_syscontext_userid", _userId);
                var p4 = new OracleParameter("p_syscontext_roleid", _roleId);
                var p5 = new OracleParameter("p_syscontext_ipaddress", _ipAddress);
                var sessionParameters = new object[] { p1, p2, p3, p4, p5 };
                var sessionSql = "BEGIN pkg_sysconappglobal.set_audit_context(p_sessionid => :p_syscontext_sessionid, p_companyid => :p_syscontext_companyid, p_userid => :p_syscontext_userid, p_roleid => :p_syscontext_roleid, p_ipaddress => :p_syscontext_ipaddress); END; ";

                _database.ExecuteSqlCommand(sessionSql, sessionParameters);
                count = _database.ExecuteSqlCommand(sql, parameters);
            }
            else
            {
                
                using (var trans = BeginTransaction())
                {
                    var p1 = new OracleParameter("p_syscontext_sessionid", _sessionId);
                    var p2 = new OracleParameter("p_syscontext_companyid", _companyId);
                    var p3 = new OracleParameter("p_syscontext_userid", _userId);
                    var p4 = new OracleParameter("p_syscontext_roleid", _roleId);
                    var p5 = new OracleParameter("p_syscontext_ipaddress", _ipAddress);
                    var sessionParameters = new object[] { p1, p2, p3, p4, p5 };
                    var sessionSql = "BEGIN pkg_sysconappglobal.set_audit_context(p_sessionid => :p_syscontext_sessionid, p_companyid => :p_syscontext_companyid, p_userid => :p_syscontext_userid, p_roleid => :p_syscontext_roleid, p_ipaddress => :p_syscontext_ipaddress); END; ";

                    _database.ExecuteSqlCommand(sessionSql, sessionParameters);
                    try
                    {
                        count = _database.ExecuteSqlCommand(sql, parameters);
                        trans.Commit();
                    }
                    catch (Exception)
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
            return count;
        }

        public int ExecuteSqlCommandSkipAuditHistory(string sql, params object[] parameters)
        {
            return _database.ExecuteSqlCommand(sql, parameters);
        }

        public int ExecuteSqlCommand(TransactionalBehavior transactionalBehavior, string sql, params object[] parameters)
        {
            if (!IsSysContext()) return _database.ExecuteSqlCommand(transactionalBehavior, sql, parameters);

            int count;
            if (CurrentTransaction.IsWithinTransaction())
            {
                var p1 = new OracleParameter("p_syscontext_sessionid", _sessionId);
                var p2 = new OracleParameter("p_syscontext_companyid", _companyId);
                var p3 = new OracleParameter("p_syscontext_userid", _userId);
                var p4 = new OracleParameter("p_syscontext_roleid", _roleId);
                var p5 = new OracleParameter("p_syscontext_ipaddress", _ipAddress);
                var sessionParameters = new object[] { p1, p2, p3, p4, p5 };
                var sessionSql = "BEGIN pkg_sysconappglobal.set_audit_context(p_sessionid => :p_syscontext_sessionid, p_companyid => :p_syscontext_companyid, p_userid => :p_syscontext_userid, p_roleid => :p_syscontext_roleid, p_ipaddress => :p_syscontext_ipaddress); END; ";

                _database.ExecuteSqlCommand(transactionalBehavior, sessionSql, sessionParameters);
                count = _database.ExecuteSqlCommand(transactionalBehavior, sql, parameters);
            }
            else
            {

                using (var trans = BeginTransaction())
                {
                    var p1 = new OracleParameter("p_syscontext_sessionid", _sessionId);
                    var p2 = new OracleParameter("p_syscontext_companyid", _companyId);
                    var p3 = new OracleParameter("p_syscontext_userid", _userId);
                    var p4 = new OracleParameter("p_syscontext_roleid", _roleId);
                    var p5 = new OracleParameter("p_syscontext_ipaddress", _ipAddress);
                    var sessionParameters = new object[] { p1, p2, p3, p4, p5 };
                    var sessionSql = "BEGIN pkg_sysconappglobal.set_audit_context(p_sessionid => :p_syscontext_sessionid, p_companyid => :p_syscontext_companyid, p_userid => :p_syscontext_userid, p_roleid => :p_syscontext_roleid, p_ipaddress => :p_syscontext_ipaddress); END; ";

                    _database.ExecuteSqlCommand(transactionalBehavior, sessionSql, sessionParameters);
                    try
                    {
                        count = _database.ExecuteSqlCommand(transactionalBehavior, sql, parameters);
                        trans.Commit();
                    }
                    catch (Exception)
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
            return count;
        }

        /// <summary>
        /// check whether cts set app global exists
        /// </summary>
        /// <returns></returns>
        private bool IsSysContext()
        {
            var appContext = "CTX_SETAPPGLOBAL";
            var appContextCount = SqlQuery<int>($"select count(1) from dba_context where namespace = '{appContext}' and schema = user").First();
            return appContextCount > 0;
        }
    }
}