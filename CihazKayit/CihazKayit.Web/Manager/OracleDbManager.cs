using Oracle.ManagedDataAccess.Client;
using Microsoft.Extensions.Configuration;

namespace CihazKayit.Managers
{
    public class OracleDbManager
    {
        private readonly string _connectionString;

        public OracleDbManager(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("OracleDb");
        }

        public OracleConnection GetConnection()
        {
            return new OracleConnection(_connectionString);
        }
    }
}