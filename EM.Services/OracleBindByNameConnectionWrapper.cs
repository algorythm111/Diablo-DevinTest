using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;

namespace EM.Services
{
    /// <summary>
    /// 
    /// </summary>
    public class OracleBindByNameConnectionWrapper : IDbConnection
    {
        private readonly Lazy<OracleConnection> _conn
            = new Lazy<OracleConnection>(() => new OracleConnection());

        public OracleBindByNameConnectionWrapper()
        { }

        public string ConnectionString
        {
            get => _conn.Value.ConnectionString;
            set => _conn.Value.ConnectionString = value;
        }

        public int ConnectionTimeout => _conn.Value.ConnectionTimeout;

        public string Database => _conn.Value.Database;

        public ConnectionState State => _conn.Value.State;

        public IDbTransaction BeginTransaction()
        {
            return _conn.Value.BeginTransaction();
        }

        public IDbTransaction BeginTransaction(IsolationLevel il)
        {
            return _conn.Value.BeginTransaction(il);
        }

        public void ChangeDatabase(string databaseName)
        {
            _conn.Value.ChangeDatabase(databaseName);
        }

        public void Close()
        {
            _conn.Value.Close();
        }

        public IDbCommand CreateCommand()
        {
            OracleCommand cmd = _conn.Value.CreateCommand();
            cmd.BindByName = true;
            return cmd;
        }

        public void Dispose()
        {
            _conn.Value.Dispose();
        }

        public void Open()
        {
            _conn.Value.Open();
        }
    }
}