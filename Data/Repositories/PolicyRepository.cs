using Dapper;
using PartnerApp.Data;

namespace PartnerApp.Data.Repositories
{
    public class PolicyRepository
    {
        private readonly DapperContext _ctx;
        public PolicyRepository(DapperContext ctx) => _ctx = ctx;

        public async Task<int> CreateAsync(int partnerId, PartnerApp.ViewModels.PolicyCreateVm vm)
        {
            const string sql = @"
INSERT INTO dbo.Policies (PartnerId, PolicyNumber, Amount)
VALUES (@PartnerId, @PolicyNumber, @Amount);
SELECT CAST(SCOPE_IDENTITY() AS int);";

            using var conn = _ctx.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(sql, new { PartnerId = partnerId, vm.PolicyNumber, vm.Amount });
        }

        // Return fresh aggregates for real-time star update
        public async Task<(int PolicyCount, decimal PolicyTotalAmount, decimal PolicyMaxAmount)> GetStatsAsync(int partnerId)
        {
            const string sql = @"
SELECT COALESCE(s.PolicyCount,0) AS PolicyCount,
       COALESCE(s.PolicyTotalAmount,0) AS PolicyTotalAmount,
       COALESCE(s.PolicyMaxAmount,0) AS PolicyMaxAmount
FROM dbo.vPartnerPolicyStats s
WHERE s.PartnerId = @partnerId;";

            using var conn = _ctx.CreateConnection();
            return await conn.QuerySingleAsync<(int, decimal, decimal)>(sql, new { partnerId });
        }
    }
}
