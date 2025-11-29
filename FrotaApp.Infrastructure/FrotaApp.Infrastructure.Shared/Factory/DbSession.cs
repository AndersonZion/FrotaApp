using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;

namespace FrotaApp.Infrastructure.Shared.Factory
{
    public class DbSession : IDisposable
    {
        public IDbConnection Connection { get; }
        public IDbTransaction Transaction { get; private set; }
        private bool _isTransactionOwner = false;

        // ✅ CONSTRUTOR DIRETO - sem SqlFactory
        public DbSession()
        {
            Connection = new SqlConnection("Server=localhost; Database=Vehicle; User=sa; Password=Admin123*; Trusted_Connection=False; TrustServerCertificate=True;");
            Connection.Open();
        }

        // ✅ MÉTODOS DAPPER
        public T ExecuteScalar<T>(string sql, object parameters = null)
        {
            if (Transaction == null)
                return Connection.ExecuteScalar<T>(sql, parameters);

            return Connection.ExecuteScalar<T>(sql, parameters, Transaction);
        }

        public IEnumerable<T> Query<T>(string sql, object parameters = null)
        {
            if (Transaction == null)
                return Connection.Query<T>(sql, parameters);

            return Connection.Query<T>(sql, parameters, Transaction);
        }

        public T QueryFirstOrDefault<T>(string sql, object parameters = null)
        {
            if (Transaction == null)
                return Connection.QueryFirstOrDefault<T>(sql, parameters);

            return Connection.QueryFirstOrDefault<T>(sql, parameters, Transaction);
        }

        public int Execute(string sql, object parameters = null)
        {
            if (Transaction == null)
                return Connection.Execute(sql, parameters);

            return Connection.Execute(sql, parameters, Transaction);
        }

        // ✅ MÉTODOS TRANSACTION
        public void BeginTransaction()
        {
            if (Transaction == null)
            {
                Transaction = Connection.BeginTransaction();
                _isTransactionOwner = true;
            }
        }

        public void Commit()
        {
            if (_isTransactionOwner && Transaction != null)
            {
                Transaction.Commit();
                Transaction = null;
                _isTransactionOwner = false;
            }
        }

        public void Rollback()
        {
            if (_isTransactionOwner && Transaction != null)
            {
                Transaction.Rollback();
                Transaction = null;
                _isTransactionOwner = false;
            }
        }

        public void Dispose()
        {
            if (_isTransactionOwner && Transaction != null)
            {
                Transaction.Rollback();
            }

            Transaction?.Dispose();
            Connection?.Dispose();
        }
    }
}