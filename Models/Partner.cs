using System;

namespace PartnerApp.Models
{
    // Mirrors dbo.Partners (for Dapper reads/writes)
    public class Partner
    {
        public int PartnerId { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string? Address { get; set; }

        // exactly 20 digits (DB enforces; UI validates too)
        public string PartnerNumber { get; set; } = "";

        // optional, validated by app + DB UDF/CK
        public string? CroatianPIN { get; set; }

        // 1=Personal, 2=Legal
        public int PartnerTypeId { get; set; }

        public DateTime CreatedAtUtc { get; set; }
        public string CreateByUser { get; set; } = "";
        public bool IsForeign { get; set; }

        // optional, 10..20 alphanumeric, unique (DB)
        public string? ExternalCode { get; set; }

        // 'M' | 'F' | 'N'
        public string Gender { get; set; } = "N";
    }
}
