using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

using static Fixel.Data.Common.Constants;

namespace Fixel.Data.Models
{
    public class FixedPricing
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public PricingType PricingType { get; private set; } = PricingType.Fixed;

        public Pricing Pricing { get; set; } = null!;

        [Required]
        [Precision(DefaultPrecision, DefaultScale)]
        public decimal Price { get; set; }
    }
}
