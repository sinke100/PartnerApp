using System;

namespace PartnerApp.Models
{
    public class Policy
    {
        public int PolicyId { get; set; }
        public int PartnerId { get; set; }
        public string PolicyNumber { get; set; } = ""; // 10..15 alphanumeric
        public decimal Amount { get; set; }            // >= 0
        public DateTime CreatedAtUtc { get; set; }
    }
}
