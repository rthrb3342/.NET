using Dapper;
using Microsoft.Data.SqlClient;
using HelloWorld.Models;
using System.Data;
using Microsoft.Extensions.Configuration;

namespace HelloWorld.Data
{
    public class DapperC
    {
        private IConfiguration _config;
        private string _connectionString = "Server=localhost;Database=Nano;TrustServerCertificate=true;Trusted_Connection=True";
        public DapperC(IConfiguration config)
        {
            _config = config;
            _connectionString = _config.GetConnectionString("DefaultConnection") ?? _connectionString;
        }

        public IEnumerable<T> LoadData<T>(string sql)
        {
            IDbConnection dbConnection = new SqlConnection(_connectionString);
            return dbConnection.Query<T>(sql);
        }

        public T SingleLoadData<T>(string sql)
        {
            IDbConnection dbConnection = new SqlConnection(_connectionString);
            return dbConnection.QuerySingle<T>(sql);
        }

        public bool ExecuteSQL(string sql)
        {
            IDbConnection dbConnection = new SqlConnection(_connectionString);
            return (dbConnection.Execute(sql) > 0);
        }

        public int ExecuteSQLWithRows(string sql)
        {
            IDbConnection dbConnection = new SqlConnection(_connectionString)   ;
            return dbConnection.Execute(sql);
        }


    }
}