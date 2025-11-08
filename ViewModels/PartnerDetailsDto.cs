namespace PartnerApp.ViewModels
{
    public class PartnerDetailsDto
    {
        public int PartnerId { get; set; }
        public string FullName { get; set; } = "";
        public string? Address { get; set; }
        public string PartnerNumber { get; set; } = "";
        public string? CroatianPIN { get; set; }
        public int PartnerTypeId { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string CreateByUser { get; set; } = "";
        public bool IsForeign { get; set; }
        public string? ExternalCode { get; set; }
        public string Gender { get; set; } = "N";
    }
}
