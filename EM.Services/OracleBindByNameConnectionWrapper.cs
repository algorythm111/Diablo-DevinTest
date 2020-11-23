using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using NewRelic.Api.Agent;

namespace EM.Services
{
    /// <summary>
    /// This wrapper is used by log4net (see log4net.config). Its main purpose is to create an OracleCommand with BindByName = true.
    /// The command will be consumed by log4net.Appender.AdoNetAppender.
    /// </summary>
    public class OracleBindByNameConnectionWrapper : IDbConnection
    {
        private readonly Lazy<OracleConnection> _conn 
            = new Lazy<OracleConnection>(() => new OracleConnection());

        /// <summary>
        /// Default constructor (required)
        /// </summary>
        public OracleBindByNameConnectionWrapper()
        { }

        /// <summary>
        /// Get/set the connection string
        /// </summary>
        public string ConnectionString
        {
            get => _conn.Value.ConnectionString;
            set => _conn.Value.ConnectionString = value;
        }

        /// <summary>
        /// Get the connection timeout
        /// </summary>
        public int ConnectionTimeout => _conn.Value.ConnectionTimeout;

        /// <summary>
        /// Get a reference to the database used by this connection
        /// </summary>
        public string Database => _conn.Value.Database;

        /// <summary>
        /// Get the current connection state
        /// </summary>
        public ConnectionState State => _conn.Value.State;

        /// <summary>
        /// Begin a transaction with the default isolation level
        /// </summary>
        /// <returns></returns>
        [Transaction]
        public IDbTransaction BeginTransaction()
        {
            return _conn.Value.BeginTransaction();
        }

        /// <summary>
        /// Begin a transaction with a specific isolation level
        /// </summary>
        /// <param name="il"></param>
        /// <returns></returns>
        [Transaction]
        public IDbTransaction BeginTransaction(IsolationLevel il)
        {
            return _conn.Value.BeginTransaction(il);
        }

        /// <summary>
        /// Switch to a different database
        /// </summary>
        /// <param name="databaseName"></param>
        [Transaction]
        public void ChangeDatabase(string databaseName)
        {
            _conn.Value.ChangeDatabase(databaseName);
        }

        /// <summary>
        /// Close the connection
        /// </summary>
        [Transaction]
        public void Close()
        {
            _conn.Value.Close();
        }

        /// <summary>
        /// Create an OracleCommand with BindByName = true
        /// </summary>
        /// <returns></returns>
        [Transaction]
        public IDbCommand CreateCommand()
        {
            OracleCommand cmd = _conn.Value.CreateCommand();
            cmd.BindByName = true;
            return cmd;
        }

        /// <summary>
        /// Dispose this connection
        /// </summary>
        [Transaction]
        public void Dispose()
        {
            _conn.Value.Dispose();
        }

        /// <summary>
        /// Open this connection
        /// </summary>
        [Transaction]
        public void Open()
        {
            _conn.Value.Open();
        }
    }
}