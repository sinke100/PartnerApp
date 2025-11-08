using System.ComponentModel.DataAnnotations;

namespace PartnerApp.Models.Validation
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class ValidOibAttribute : ValidationAttribute
    {
        public ValidOibAttribute()
        {
            ErrorMessage = "Neispravan OIB (provjera kontrolnog broja nije prošla).";
        }

        public override bool IsValid(object? value)
        {
            if (value == null) return true; // optional field
            string s = value.ToString()!;
            return OibValidator.IsValid(s);
        }
    }
}
