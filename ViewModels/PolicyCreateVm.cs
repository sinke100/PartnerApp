#nullable enable
using System.ComponentModel.DataAnnotations;

namespace PartnerApp.ViewModels
{
    public class PolicyCreateVm
    {
        [Required, RegularExpression(@"^[A-Za-z0-9]{10,15}$", ErrorMessage = "PolicyNumber must be 10–15 alphanumeric.")]
        public string PolicyNumber { get; set; } = "";

        [Required, Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "Amount must be >= 0.")]
        public decimal Amount { get; set; }

    }
}
