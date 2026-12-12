using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Fixel.Data.Models
{
    [Index(nameof(RepairTicketId), IsUnique = true)]
    public class Pricing
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public PricingType PricingType { get; set; }

        public HourlyPricing? HourlyPricing { get; set; }

        public FixedPricing? FixedPricing { get; set; }

        [Required]
        public int RepairTicketId { get; set; }

        [ForeignKey(nameof(RepairTicketId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public RepairTicket RepairTicket { get; set; } = null!;
    }

    public enum PricingType
    {
        Hourly = 0,
        Fixed = 1
    }
}
