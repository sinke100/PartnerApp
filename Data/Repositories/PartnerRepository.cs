using Dapper;
using PartnerApp.Data;
using PartnerApp.ViewModels;

namespace PartnerApp.Data.Repositories
{
    public class PartnerRepository
    {
        private readonly DapperContext _ctx;
        public PartnerRepository(DapperContext ctx) => _ctx = ctx;

        // List page: join Partners with the aggregate view
        public async Task<IEnumerable<PartnerListItemVm>> GetForListAsync()
        {
            const string sql = @"
SELECT  p.PartnerId,
        (p.FirstName + ' ' + p.LastName) AS FullName,
        p.PartnerNumber, p.CroatianPIN, p.PartnerTypeId, p.CreatedAtUtc, p.IsForeign, p.Gender,
        COALESCE(s.PolicyCount,0) AS PolicyCount,
        COALESCE(s.PolicyTotalAmount,0) AS PolicyTotalAmount,
        COALESCE(s.PolicyMaxAmount,0) AS PolicyMaxAmount,
        COALESCE(s.HasHighValuePolicy_Max, 0) AS HasHighValuePolicy_Max,
        COALESCE(s.HasHighValuePolicy_Sum, 0) AS HasHighValuePolicy_Sum
FROM dbo.Partners p
LEFT JOIN dbo.vPartnerPolicyStats s ON s.PartnerId = p.PartnerId
ORDER BY p.CreatedAtUtc DESC;";

            using var conn = _ctx.CreateConnection();
            return await conn.QueryAsync<PartnerListItemVm>(sql);
        }

        // Details for modal (returns an anonymous-like object, use dynamic)
        public async Task<PartnerDetailsDto?> GetDetailsAsync(int id)
        {
            const string sql = @"
SELECT
    p.PartnerId,
    (p.FirstName + ' ' + p.LastName) AS FullName,
    p.Address, p.PartnerNumber, p.CroatianPIN, p.PartnerTypeId,
    p.CreatedAtUtc, p.CreateByUser, p.IsForeign, p.ExternalCode, p.Gender
FROM dbo.Partners p
WHERE p.PartnerId = @id;";

            using var conn = _ctx.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<PartnerDetailsDto>(sql, new { id });
        }


        // Create partner (uses your VM that already validates input)
        public async Task<int> CreateAsync(PartnerApp.ViewModels.PartnerCreateVm vm)
        {
            const string sql = @"
INSERT INTO dbo.Partners
(FirstName, LastName, Address, PartnerNumber, CroatianPIN,
 PartnerTypeId, CreateByUser, IsForeign, ExternalCode, Gender)
VALUES
(@FirstName, @LastName, @Address, @PartnerNumber, @CroatianPIN,
 @PartnerTypeId, @CreateByUser, @IsForeign, @ExternalCode, @Gender);
SELECT CAST(SCOPE_IDENTITY() AS int);";

            using var conn = _ctx.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(sql, vm);
        }
        public async Task<bool> ExistsPartnerNumberAsync(string partnerNumber)
        {
            const string sql = @"SELECT 1 FROM dbo.Partners WHERE PartnerNumber = @partnerNumber";
            using var conn = _ctx.CreateConnection();
            var r = await conn.ExecuteScalarAsync<int?>(sql, new { partnerNumber });
            return r.HasValue;
        }

        // Does a partner with this email already exist?
        public async Task<bool> ExistsEmailAsync(string email)
        {
            const string sql = @"SELECT 1 FROM dbo.Partners WHERE CreateByUser = @email";
            using var conn = _ctx.CreateConnection();
            var r = await conn.ExecuteScalarAsync<int?>(sql, new { email });
            return r.HasValue;
        }

        // Does a partner with this ExternalCode already exist? (skip check when null/empty)
        public async Task<bool> ExistsExternalCodeAsync(string? externalCode)
        {
            if (string.IsNullOrWhiteSpace(externalCode))
                return false;

            const string sql = @"SELECT 1 FROM dbo.Partners WHERE ExternalCode = @externalCode";
            using var conn = _ctx.CreateConnection();
            var r = await conn.ExecuteScalarAsync<int?>(sql, new { externalCode });
            return r.HasValue;
        }

        // Does a partner with this OIB already exist? (skip check when null/empty)
        public async Task<bool> ExistsOIB(string? CroatianPIN)
        {
            if (string.IsNullOrWhiteSpace(CroatianPIN))
                return false;

            const string sql = @"SELECT 1 FROM dbo.Partners WHERE CroatianPIN = @CroatianPIN";
            using var conn = _ctx.CreateConnection();
            var r = await conn.ExecuteScalarAsync<int?>(sql, new { CroatianPIN });
            return r.HasValue;
        }
    }
}
