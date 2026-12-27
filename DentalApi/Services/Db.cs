using System.Data.SqlClient;

namespace DentalApi.Services
{
    public class Db
    {
        private readonly string _conn;
        public Db(IConfiguration cfg) => _conn = cfg.GetConnectionString("Default")!;
        public SqlConnection Conn() => new SqlConnection(_conn);
    }
}