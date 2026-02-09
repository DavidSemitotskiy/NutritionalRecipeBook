using System.Data;
using Microsoft.Data.SqlClient;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Infrastructure.Services
{
    public class SqlConnectionFactory : IConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IDbConnection Create()
        {
            return new SqlConnection(_connectionString);
        }
    }
}