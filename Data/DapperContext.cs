using System.Data;
using Microsoft.Data.SqlClient;

namespace PartnerApp.Data
{
    public class DapperContext
    {
        private readonly string _cs;
        public DapperContext(IConfiguration cfg)
            => _cs = cfg.GetConnectionString("DefaultConnection")
                        ?? throw new InvalidOperationException("Missing DefaultConnection.");
        public IDbConnection CreateConnection() => new SqlConnection(_cs);
    }
}
