using Dapper;
using Microsoft.AspNetCore.Mvc;
using PartnerApp.Data;

namespace PartnerApp.Controllers
{
    public class HealthController : Controller
    {
        private readonly DapperContext _ctx;
        public HealthController(DapperContext ctx) => _ctx = ctx;

        // Quick JSON check: db time + table count + partners count
        [HttpGet("/health/db")]
        public async Task<IActionResult> Db()
        {
            using var conn = _ctx.CreateConnection();
            var nowUtc = await conn.ExecuteScalarAsync<DateTime>("SELECT GETUTCDATE()");
            var tableCount = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM sys.tables");
            var partners = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM dbo.Partners");
            return Ok(new { nowUtc, tableCount, partners });
        }
    }
}
