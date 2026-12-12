using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using static Fixel.Data.Common.Constants;

namespace Fixel.Data.Models
{

    public class HourlyPricing
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public PricingType PricingType { get; private set; } = PricingType.Hourly;

        public Pricing Pricing { get; set; } = null!;

        [Required]
        [Precision(DefaultPrecision, DefaultScale)]
        public decimal Hours { get; set; }

        [Required]
        [Precision(DefaultPrecision, DefaultScale)]
        public decimal Rate { get; set; }
    }
}
