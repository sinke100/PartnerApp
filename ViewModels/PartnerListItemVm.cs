using System;

namespace PartnerApp.ViewModels
{
    public class PartnerListItemVm
    {
        public int PartnerId { get; set; }
        public string FullName { get; set; } = "";
        public string PartnerNumber { get; set; } = "";
        public string? CroatianPIN { get; set; }
        public int PartnerTypeId { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public bool IsForeign { get; set; }
        public string Gender { get; set; } = "N";

        // Aggregates from vPartnerPolicyStats:
        public int PolicyCount { get; set; }
        public decimal PolicyTotalAmount { get; set; }
        public decimal PolicyMaxAmount { get; set; }
        public bool HasHighValuePolicy_Max { get; set; }
        public bool HasHighValuePolicy_Sum { get; set; }

        // Choose star rule (SUM version as agreed)
        public bool Star => PolicyCount > 5 || HasHighValuePolicy_Sum;
    }
}
