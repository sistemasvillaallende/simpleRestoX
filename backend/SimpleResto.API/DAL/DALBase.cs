using System.Data.SqlClient;

namespace SimpleResto.API.DAL
{
    public class DALBase
    {
        private readonly string _connectionString;

        public DALBase(IConfiguration configuration)
        {
            var connStr = configuration.GetConnectionString("DefaultConnection");
            if (connStr is null)
                throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no está configurada.");
            _connectionString = connStr;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

    }
}
