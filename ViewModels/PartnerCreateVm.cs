#nullable enable
using System.ComponentModel.DataAnnotations;
using PartnerApp.Models.Validation; // for [ValidOib]

namespace PartnerApp.ViewModels
{
    public class PartnerCreateVm
    {
        [Required, MinLength(2), MaxLength(255)]
        [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿČčĆćŽžŠšĐđ0-9 \-'\.]+$",
    ErrorMessage = "Only letters, numbers, space, - ' . are allowed.")]
        public string FirstName { get; set; } = "";

        [Required, MinLength(2), MaxLength(255)]
        [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿČčĆćŽžŠšĐđ0-9 \-'\.]+$",
            ErrorMessage = "Only letters, numbers, space, - ' . are allowed.")]
        public string LastName { get; set; } = "";

        [MaxLength(255)]
        public string? Address { get; set; }

        // exactly 20 digits
        [Required, RegularExpression(@"^\d{20}$", ErrorMessage = "PartnerNumber must have exactly 20 digits.")]
        public string PartnerNumber { get; set; } = "";

        // OIB optional but must pass checksum if present
        [ValidOib]
        public string? CroatianPIN { get; set; }

        // Only 1 or 2 (Personal/Legal)
        [Required, Range(1, 2)]
        public int PartnerTypeId { get; set; }

        [Required, EmailAddress, MaxLength(255)]
        public string CreateByUser { get; set; } = "";

        [Required]
        public bool IsForeign { get; set; }

        // optional, 10..20 alphanumeric
        [RegularExpression(@"^[A-Za-z0-9]{10,20}$", ErrorMessage = "ExternalCode must be 10–20 alphanumeric characters.")]
        public string? ExternalCode { get; set; }

        // 'M' | 'F' | 'N'
        [Required, RegularExpression(@"^[MFN]$", ErrorMessage = "Gender must be M, F or N.")]
        public string Gender { get; set; } = "N";
    }
}
